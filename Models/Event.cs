using System.ComponentModel.DataAnnotations;

namespace AcademicEventAPI.Models;

public class Event
{
    // Encapsulation: setters are private to protect invariants
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public string Location { get; private set; }

    public List<Activity> Activities { get; private set; } = new();

    public Event(int id, string name, string description, DateTime start, DateTime end, string location)
    {
        Id = id;
        Name = name;
        Description = description;
        StartDate = start;
        EndDate = end;
        Location = location;
    }

    public void AddActivity(Activity activity)
    {
        if (activity.EventId != Id) throw new ArgumentException("Activity belongs to different event");
        Activities.Add(activity);
    }
}