using AcademicEventAPI.Models;

namespace AcademicEventAPI.Services.Interfaces;

public interface IEventService
{
    IEnumerable<Event> GetAll(string? search = null, string? sort = null);
    Event GetById(int id);
    IEnumerable<Activity> GetAllActivities();
}