using System.ComponentModel.DataAnnotations;

namespace AcademicEventAPI.DTOs;

public class ParticipantDTO
{
    [Required]
    public required string Name { get; set; }
    [Required]
    [EmailAddress]
    public required string Email { get; set; }
    public string? Institution { get; set; }
}