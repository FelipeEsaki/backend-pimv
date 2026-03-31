using AcademicEventAPI.DTOs;
using AcademicEventAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AcademicEventAPI.Controllers;

[ApiController]
[Route("participants")]
public class ParticipantController : ControllerBase
{
    private readonly IParticipantService _participantService;

    public ParticipantController(IParticipantService participantService)
    {
        _participantService = participantService;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search, [FromQuery] string? sort)
    {
        var participants = _participantService.GetAll(search, sort);
        return Ok(participants);
    }

    [HttpPost]
    public IActionResult Create([FromBody] ParticipantDTO dto)
    {
        var p = _participantService.Create(dto);
        return CreatedAtAction(nameof(GetAll), new { id = p.Id }, p);
    }
}