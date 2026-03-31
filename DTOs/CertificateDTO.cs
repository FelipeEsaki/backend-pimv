using System.ComponentModel.DataAnnotations;

namespace AcademicEventAPI.DTOs;

public class CertificateDTO
{
    [Required]
    public int ParticipantId { get; set; }
    [Required]
    public int EventId { get; set; }
    [Required]
    public int WorkloadHours { get; set; }
}