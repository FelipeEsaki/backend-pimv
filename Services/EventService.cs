using AcademicEventAPI.Models;
using AcademicEventAPI.Repositories;
using AcademicEventAPI.Services.Interfaces;

namespace AcademicEventAPI.Services;

public class EventService : IEventService
{
    private readonly FakeDatabase _db;

    public EventService(FakeDatabase db)
    {
        _db = db;
    }

    public IEnumerable<Event> GetAll(string? search = null, string? sort = null)
    {
        var q = _db.Events.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            q = q.Where(e => e.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                         || e.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        q = sort?.ToLower() switch
        {
            "startdate" => q.OrderBy(e => e.StartDate),
            "enddate" => q.OrderBy(e => e.EndDate),
            _ => q
        };

        return q.ToList();
    }

    public Event GetById(int id)
    {
        var ev = _db.Events.FirstOrDefault(e => e.Id == id);
        if (ev == null) throw new Exceptions.NotFoundException($"Event {id} not found");
        return ev;
    }

    public IEnumerable<Activity> GetAllActivities()
    {
        return _db.Activities.OrderBy(a => a.DateTime).ToList();
    }
}