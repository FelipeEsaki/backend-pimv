using AcademicEventAPI.Models;

namespace AcademicEventAPI.Repositories;

public class FakeDatabase
{
    public List<Event> Events { get; } = new();
    public List<Activity> Activities { get; } = new();
    public List<Participant> Participants { get; } = new();
    public List<Registration> Registrations { get; } = new();
    public List<Certificate> Certificates { get; } = new();
}