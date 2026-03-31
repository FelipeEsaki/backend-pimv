using AcademicEventAPI.DTOs;
using AcademicEventAPI.Models;
using AcademicEventAPI.Repositories;
using AcademicEventAPI.Services.Interfaces;

namespace AcademicEventAPI.Services;

public class RegistrationService : IRegistrationService
{
    private readonly FakeDatabase _db;
    private readonly ILogger<RegistrationService> _logger;
    private readonly IFileRepository _files;
    private int _nextId = 2000;

    public RegistrationService(FakeDatabase db, ILogger<RegistrationService> logger, IFileRepository files)
    {
        _db = db;
        _logger = logger;
        _files = files;
    }

    public IEnumerable<Registration> GetAll(int? participantId = null, int? eventId = null)
    {
        var q = _db.Registrations.AsQueryable();
        if (participantId.HasValue) q = q.Where(r => r.ParticipantId == participantId.Value);
        if (eventId.HasValue) q = q.Where(r => r.EventId == eventId.Value);
        return q.OrderByDescending(r => r.RegistrationDate).ToList();
    }

    public Registration Create(RegistrationDTO dto)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            // Validate participant and event exist
            var participant = _db.Participants.FirstOrDefault(p => p.Id == dto.ParticipantId)
                ?? throw new Exceptions.NotFoundException("Participant not found");
            var ev = _db.Events.FirstOrDefault(e => e.Id == dto.EventId)
                ?? throw new Exceptions.NotFoundException("Event not found");

            // Business rule: no duplicate registration
            if (_db.Registrations.Any(r => r.ParticipantId == dto.ParticipantId && r.EventId == dto.EventId))
                throw new Exceptions.BusinessException("Participant already registered for this event");

            var reg = new Registration
            {
                Id = ++_nextId,
                ParticipantId = dto.ParticipantId,
                EventId = dto.EventId,
                RegistrationDate = DateTime.UtcNow,
                Status = RegistrationStatus.Confirmed
            };

            _db.Registrations.Add(reg);
            _logger.LogInformation("Registration {Id} created for participant {Participant} in event {Event}", reg.Id, participant.Name, ev.Name);

            try
            {
                _files.Save("registrations.json", _db.Registrations);
            }
            catch (Exceptions.BusinessException ex)
            {
                _logger.LogError(ex, "Failed to persist registrations to disk");
                throw;
            }

            return reg;
        }
        finally
        {
            sw.Stop();
            _logger.LogInformation("Registration creation took {Ms} ms", sw.ElapsedMilliseconds);
        }
    }
}