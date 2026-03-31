using System.ComponentModel.DataAnnotations;

namespace AcademicEventAPI.DTOs;

public class RegistrationDTO
{
    [Required]
    public int ParticipantId { get; set; }
    [Required]
    public int EventId { get; set; }
}