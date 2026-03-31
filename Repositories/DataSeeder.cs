using AcademicEventAPI.Models;

namespace AcademicEventAPI.Repositories;

public class DataSeeder
{
    private readonly FakeDatabase _db;
    private readonly IFileRepository _files;
    private int _eventId = 1;
    private int _activityId = 1;
    private int _participantId = 1;
    private int _registrationId = 1;
    private int _certificateId = 1;

    public DataSeeder(FakeDatabase db, IFileRepository files)
    {
        _db = db;
        _files = files;
    }

    public void Seed()
    {
        // If files exist, load from disk
        var events = _files.Load<Event>("events.json");
        var activities = _files.Load<Activity>("activities.json");
        var participants = _files.Load<Participant>("participants.json");
        var registrations = _files.Load<Registration>("registrations.json");
        var certificates = _files.Load<Certificate>("certificates.json");

        if (events != null && activities != null && participants != null && registrations != null && certificates != null)
        {
            _db.Events.AddRange(events);
            _db.Activities.AddRange(activities);
            _db.Participants.AddRange(participants);
            _db.Registrations.AddRange(registrations);
            _db.Certificates.AddRange(certificates);
            return;
        }

        if (_db.Events.Any()) return; // already seeded

        // Create 3 events
        var e1 = new Event(_eventId++, "Congresso Brasileiro de Computação", "Evento anual de computação", DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(12), "São Paulo");
        var e2 = new Event(_eventId++, "Simpósio de Engenharia", "Discussões sobre engenharia moderna", DateTime.UtcNow.AddDays(20), DateTime.UtcNow.AddDays(22), "Rio de Janeiro");
        var e3 = new Event(_eventId++, "Workshop de IA", "Capacitação em inteligência artificial", DateTime.UtcNow.AddDays(30), DateTime.UtcNow.AddDays(30).AddHours(8), "Belo Horizonte");

        _db.Events.AddRange(new[] { e1, e2, e3 });

        // 15 activities distributed among events
        var activitiesList = new List<Activity>
        {
            new Activity{ Id = _activityId++, Title = "Palestra: Computação Quântica", Speaker = "Ana Maria", DateTime = DateTime.UtcNow.AddDays(10).AddHours(9), Duration = TimeSpan.FromHours(2), EventId = e1.Id},
            new Activity{ Id = _activityId++, Title = "Mesa Redonda: Segurança", Speaker = "João Silva", DateTime = DateTime.UtcNow.AddDays(10).AddHours(11), Duration = TimeSpan.FromHours(1), EventId = e1.Id},
            new Activity{ Id = _activityId++, Title = "Palestra: DevOps", Speaker = "Carlos Souza", DateTime = DateTime.UtcNow.AddDays(11).AddHours(9), Duration = TimeSpan.FromHours(1.5), EventId = e1.Id},
            new Activity{ Id = _activityId++, Title = "Workshop: CAD", Speaker = "Mariana Rocha", DateTime = DateTime.UtcNow.AddDays(20).AddHours(9), Duration = TimeSpan.FromHours(3), EventId = e2.Id},
            new Activity{ Id = _activityId++, Title = "Palestra: Materiais", Speaker = "Pedro Alves", DateTime = DateTime.UtcNow.AddDays(20).AddHours(14), Duration = TimeSpan.FromHours(1), EventId = e2.Id},
            new Activity{ Id = _activityId++, Title = "Oficina: Estruturas", Speaker = "Luciana Lima", DateTime = DateTime.UtcNow.AddDays(21).AddHours(9), Duration = TimeSpan.FromHours(2), EventId = e2.Id},
            new Activity{ Id = _activityId++, Title = "Palestra: Redes Neurais", Speaker = "Ricardo Pereira", DateTime = DateTime.UtcNow.AddDays(30).AddHours(9), Duration = TimeSpan.FromHours(2), EventId = e3.Id},
            new Activity{ Id = _activityId++, Title = "Hands-on: TensorFlow", Speaker = "Fernanda Castro", DateTime = DateTime.UtcNow.AddDays(30).AddHours(11), Duration = TimeSpan.FromHours(3), EventId = e3.Id},
            new Activity{ Id = _activityId++, Title = "Keynote: Ética em IA", Speaker = "Mário Gomes", DateTime = DateTime.UtcNow.AddDays(30).AddHours(15), Duration = TimeSpan.FromHours(1), EventId = e3.Id},
            new Activity{ Id = _activityId++, Title = "Sessão: Startups", Speaker = "Beatriz Dias", DateTime = DateTime.UtcNow.AddDays(10).AddHours(14), Duration = TimeSpan.FromHours(1), EventId = e1.Id},
            new Activity{ Id = _activityId++, Title = "Painel: Educação", Speaker = "Henrique Nunes", DateTime = DateTime.UtcNow.AddDays(20).AddHours(16), Duration = TimeSpan.FromHours(1), EventId = e2.Id},
            new Activity{ Id = _activityId++, Title = "Mesa: Pesquisa", Speaker = "Paula Teixeira", DateTime = DateTime.UtcNow.AddDays(11).AddHours(14), Duration = TimeSpan.FromHours(1), EventId = e1.Id},
            new Activity{ Id = _activityId++, Title = "Lab: Robótica", Speaker = "Diego Martins", DateTime = DateTime.UtcNow.AddDays(21).AddHours(14), Duration = TimeSpan.FromHours(2), EventId = e2.Id},
            new Activity{ Id = _activityId++, Title = "Boas-vindas", Speaker = "Comitê", DateTime = DateTime.UtcNow.AddDays(10).AddHours(8), Duration = TimeSpan.FromHours(0.5), EventId = e1.Id},
            new Activity{ Id = _activityId++, Title = "Encerramento", Speaker = "Comitê", DateTime = DateTime.UtcNow.AddDays(30).AddHours(18), Duration = TimeSpan.FromHours(0.5), EventId = e3.Id}
        };

        _db.Activities.AddRange(activitiesList);

        // Attach activities to events
        foreach (var a in activitiesList)
        {
            var ev = _db.Events.First(e => e.Id == a.EventId);
            ev.AddActivity(a);
        }

        // 10 participants (Brazilian names)
        var names = new[] { "Miguel Santos", "Laura Oliveira", "Gustavo Ferreira", "Mariana Souza", "Lucas Pereira", "Ana Costa", "Bruno Almeida", "Camila Rodrigues", "Felipe Lima", "Isabela Carvalho" };
        foreach (var n in names)
        {
            _db.Participants.Add(new Participant(_participantId++, n, n.ToLower().Replace(' ', '.') + "@exemplo.com", "Universidade Federal"));
        }

        // 10 registrations
        var rnd = new Random(42);
        for (int i = 0; i < 10; i++)
        {
            var participant = _db.Participants[rnd.Next(_db.Participants.Count)];
            var ev = _db.Events[rnd.Next(_db.Events.Count)];
            if (_db.Registrations.Any(r => r.ParticipantId == participant.Id && r.EventId == ev.Id)) continue;
            _db.Registrations.Add(new Registration { Id = _registrationId++, ParticipantId = participant.Id, EventId = ev.Id, RegistrationDate = DateTime.UtcNow.AddDays(-rnd.Next(1,20)), Status = RegistrationStatus.Confirmed });
        }

        // 5 certificates
        for (int i = 0; i < 5; i++)
        {
            var participant = _db.Participants[i];
            var ev = _db.Events[i % _db.Events.Count];
            _db.Certificates.Add(new Certificate { Id = _certificateId++, ParticipantId = participant.Id, EventId = ev.Id, WorkloadHours = 8, IssueDate = DateTime.UtcNow.AddDays(-i) });
        }

        // Save to disk
        try
        {
            _files.Save("events.json", _db.Events);
            _files.Save("activities.json", _db.Activities);
            _files.Save("participants.json", _db.Participants);
            _files.Save("registrations.json", _db.Registrations);
            _files.Save("certificates.json", _db.Certificates);
        }
        catch (Exceptions.BusinessException)
        {
            // If saving fails, just continue with in-memory only but log could be added
        }
    }
}