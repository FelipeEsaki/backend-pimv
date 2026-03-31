namespace AcademicEventAPI.Models;

public class Participant
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string Institution { get; private set; }

    public Participant(int id, string name, string email, string institution)
    {
        Id = id;
        Name = name;
        Email = email;
        Institution = institution;
    }
}