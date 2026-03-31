using AcademicEventAPI.DTOs;
using AcademicEventAPI.Models;
using AcademicEventAPI.Repositories;
using AcademicEventAPI.Services.Interfaces;
using System.Linq;
using AcademicEventAPI.Helpers;
using Microsoft.Extensions.Logging;

namespace AcademicEventAPI.Services;

public class ParticipantService : IParticipantService
{
    private readonly FakeDatabase _db;
    private readonly IFileRepository _files;
    private readonly ILogger<ParticipantService> _logger;
    private int _nextId = 1000;

    public ParticipantService(FakeDatabase db, IFileRepository files, ILogger<ParticipantService> logger)
    {
        _db = db;
        _files = files;
        _logger = logger;
    }

    public IEnumerable<Participant> GetAll(string? search = null, string? sort = null) =>
        _db.Participants
            .AsQueryable()
            .WhereIf(!string.IsNullOrWhiteSpace(search), p => p.Name.Contains(search!, StringComparison.OrdinalIgnoreCase) || p.Institution.Contains(search!, StringComparison.OrdinalIgnoreCase))
            .ApplySort(sort)
            .ToList();

    public Participant Create(ParticipantDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Email))
            throw new Exceptions.BusinessException("Name and Email are required");

        var p = new Participant(++_nextId, dto.Name, dto.Email, dto.Institution ?? string.Empty);
        _db.Participants.Add(p);

        try
        {
            _files.Save("participants.json", _db.Participants);
        }
        catch (Exceptions.BusinessException ex)
        {
            _logger.LogError(ex, "Failed to persist participants to disk");
            throw;
        }

        return p;
    }
}
