namespace AcademicEventAPI.Models;

public enum RegistrationStatus { Pending, Confirmed, Cancelled }

public class Registration
{
    public int Id { get; set; }
    public int ParticipantId { get; set; }
    public int EventId { get; set; }
    public DateTime RegistrationDate { get; set; }
    public RegistrationStatus Status { get; set; }
}