using AcademicEventAPI.DTOs;
using AcademicEventAPI.Models;

namespace AcademicEventAPI.Services.Interfaces;

public interface IRegistrationService
{
    IEnumerable<Registration> GetAll(int? participantId = null, int? eventId = null);
    Registration Create(RegistrationDTO dto);
}