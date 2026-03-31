namespace AcademicEventAPI.Helpers;

public class CertificateGenerator
{
    // Simulate generation of certificate content (no files)
    public string Generate(string participantName, string eventName, int hours, DateTime issueDate)
    {
        return $"Certificate for {participantName} - {eventName} ({hours}h) issued on {issueDate:yyyy-MM-dd}";
    }
}