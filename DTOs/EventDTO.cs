using System.ComponentModel.DataAnnotations;

namespace AcademicEventAPI.DTOs;

public class EventDTO
{
    [Required]
    public required string Name { get; set; }
    public string? Description { get; set; }
}