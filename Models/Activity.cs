namespace AcademicEventAPI.Models;

public class Activity
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Speaker { get; set; }
    public DateTime DateTime { get; set; }
    public TimeSpan Duration { get; set; }
    public int EventId { get; set; }
}