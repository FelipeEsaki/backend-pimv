using AcademicEventAPI.DTOs;
using AcademicEventAPI.Models;

namespace AcademicEventAPI.Services.Interfaces;

public interface IParticipantService
{
    // Support optional filtering and sorting using LINQ in the implementation
    IEnumerable<Participant> GetAll(string? search = null, string? sort = null);
    Participant Create(ParticipantDTO dto);
}
