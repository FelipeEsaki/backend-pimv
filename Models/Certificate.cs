namespace AcademicEventAPI.Models;

public class Certificate
{
    public int Id { get; set; }
    public int ParticipantId { get; set; }
    public int EventId { get; set; }
    public int WorkloadHours { get; set; }
    public DateTime IssueDate { get; set; }
}