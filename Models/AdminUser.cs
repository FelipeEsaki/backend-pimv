namespace AcademicEventAPI.Models;

public class AdminUser : User
{
    public int PermissionLevel { get; set; }
}