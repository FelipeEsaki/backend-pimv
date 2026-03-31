using AcademicEventAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AcademicEventAPI.Controllers;

[ApiController]
[Route("activities")]
public class ActivityController : ControllerBase
{
    private readonly IEventService _eventService;

    public ActivityController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var activities = _eventService.GetAllActivities();
        return Ok(activities);
    }
}