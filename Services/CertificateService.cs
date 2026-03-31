using AcademicEventAPI.Helpers;
using AcademicEventAPI.Models;
using AcademicEventAPI.Repositories;
using AcademicEventAPI.Services.Interfaces;

namespace AcademicEventAPI.Services;

public class CertificateService : ICertificateService
{
    private readonly FakeDatabase _db;
    private readonly ILogger<CertificateService> _logger;
    private readonly CertificateGenerator _generator;
    private readonly IFileRepository _files;
    private int _nextId = 3000;

    public CertificateService(FakeDatabase db, ILogger<CertificateService> logger, CertificateGenerator generator, IFileRepository files)
    {
        _db = db;
        _logger = logger;
        _generator = generator;
        _files = files;
    }

    public IEnumerable<Certificate> GetByParticipant(int participantId)
    {
        return _db.Certificates.Where(c => c.ParticipantId == participantId)
            .OrderByDescending(c => c.IssueDate).ToList();
    }

    public Certificate GenerateCertificate(int participantId, int eventId, int hours)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var participant = _db.Participants.FirstOrDefault(p => p.Id == participantId) ?? throw new Exceptions.NotFoundException("Participant not found");
            var ev = _db.Events.FirstOrDefault(e => e.Id == eventId) ?? throw new Exceptions.NotFoundException("Event not found");

            var cert = new Certificate
            {
                Id = ++_nextId,
                ParticipantId = participantId,
                EventId = eventId,
                WorkloadHours = hours,
                IssueDate = DateTime.UtcNow
            };

            // Simulate generation
            var content = _generator.Generate(participant.Name, ev.Name, hours, cert.IssueDate);
            _logger.LogInformation("Generated certificate content: {Content}", content);

            _db.Certificates.Add(cert);

            try
            {
                _files.Save("certificates.json", _db.Certificates);
            }
            catch (Exceptions.BusinessException ex)
            {
                _logger.LogError(ex, "Failed to persist certificates to disk");
                throw;
            }

            return cert;
        }
        finally
        {
            sw.Stop();
            _logger.LogInformation("Certificate generation took {Ms} ms", sw.ElapsedMilliseconds);
        }
    }
}