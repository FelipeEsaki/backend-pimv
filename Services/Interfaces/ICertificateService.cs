using AcademicEventAPI.Models;

namespace AcademicEventAPI.Services.Interfaces;

public interface ICertificateService
{
    IEnumerable<Certificate> GetByParticipant(int participantId);
    Certificate GenerateCertificate(int participantId, int eventId, int hours);
}