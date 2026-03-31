using AcademicEventAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AcademicEventAPI.DTOs;


namespace AcademicEventAPI.Controllers;

[ApiController]
[Route("certificates")]
public class CertificateController : ControllerBase
{
    private readonly ICertificateService _certificateService;

    public CertificateController(ICertificateService certificateService)
    {
        _certificateService = certificateService;
    }

    [HttpGet("{participantId:int}")]
    public IActionResult GetByParticipant(int participantId)
    {
        var certs = _certificateService.GetByParticipant(participantId);
        return Ok(certs);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CertificateDTO dto)
    {
        var cert = _certificateService.GenerateCertificate(dto.ParticipantId, dto.EventId, dto.WorkloadHours);
        return CreatedAtAction(nameof(GetByParticipant), new { participantId = cert.ParticipantId }, cert);
    }
}