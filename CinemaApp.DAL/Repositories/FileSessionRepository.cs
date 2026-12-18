using System.Globalization;
using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories.FileStorage;

public class FileSessionRepository : ISessionRepository
{
    private const char Separator = '|';
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private readonly string _filePath;

    public FileSessionRepository(string filePath)
    {
        _filePath = filePath;
        string? folder = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);
    }

    public List<Session> GetAll() => Load();

    public Session? GetById(int id) => Load().FirstOrDefault(s => s.Id == id);

    public void Add(Session session)
    {
        var sessions = Load();
        session.Id = sessions.Count == 0 ? 1 : sessions.Max(s => s.Id) + 1;
        sessions.Add(session);
        Save(sessions);
    }

    public void Update(Session session)
    {
        var sessions = Load();
        var existing = sessions.FirstOrDefault(s => s.Id == session.Id);
        if (existing == null) return;

        existing.MovieId = session.MovieId;
        existing.HallNumber = session.HallNumber;
        existing.StartTime = session.StartTime;
        existing.TicketPrice = session.TicketPrice;
        Save(sessions);
    }

    public void Delete(int id)
    {
        var sessions = Load();
        if (sessions.RemoveAll(s => s.Id == id) > 0)
            Save(sessions);
    }

    private List<Session> Load()
    {
        if (!File.Exists(_filePath))
            return new List<Session>();

        var sessions = new List<Session>();
        foreach (var line in File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split(Separator);
            sessions.Add(new Session
            {
                Id = int.Parse(parts[0]),
                MovieId = int.Parse(parts[1]),
                HallNumber = int.Parse(parts[2]),
                StartTime = DateTime.ParseExact(parts[3], DateFormat, CultureInfo.InvariantCulture),
                TicketPrice = decimal.Parse(parts[4], CultureInfo.InvariantCulture)
            });
        }
        return sessions;
    }

    private void Save(List<Session> sessions)
    {
        var lines = sessions.Select(s =>
            $"{s.Id}{Separator}{s.MovieId}{Separator}{s.HallNumber}{Separator}{s.StartTime.ToString(DateFormat, CultureInfo.InvariantCulture)}{Separator}{s.TicketPrice.ToString("0.00", CultureInfo.InvariantCulture)}");
        File.WriteAllLines(_filePath, lines);
    }
}