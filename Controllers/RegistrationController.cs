using AcademicEventAPI.DTOs;
using AcademicEventAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AcademicEventAPI.Controllers;

[ApiController]
[Route("registrations")]
public class RegistrationController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] int? participantId, [FromQuery] int? eventId)
    {
        var regs = _registrationService.GetAll(participantId, eventId);
        return Ok(regs);
    }

    [HttpPost]
    public IActionResult Create([FromBody] RegistrationDTO dto)
    {
        var reg = _registrationService.Create(dto);
        return CreatedAtAction(nameof(GetAll), new { id = reg.Id }, reg);
    }
}