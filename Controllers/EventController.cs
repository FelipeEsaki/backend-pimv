using AcademicEventAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AcademicEventAPI.Controllers;

[ApiController]
[Route("events")]
public class EventController : ControllerBase
{
    private readonly IEventService _eventService;
    private readonly ILogger<EventController> _logger;

    public EventController(IEventService eventService, ILogger<EventController> logger)
    {
        _eventService = eventService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search, [FromQuery] string? sort)
    {
        var events = _eventService.GetAll(search, sort);
        return Ok(events);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var ev = _eventService.GetById(id);
        return Ok(ev);
    }
}