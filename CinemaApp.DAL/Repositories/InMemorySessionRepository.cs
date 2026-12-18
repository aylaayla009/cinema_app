using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories.InMemory;

public class InMemorySessionRepository : ISessionRepository
{
    private static readonly List<Session> _sessions = new();

    public List<Session> GetAll() => _sessions.ToList();

    public Session? GetById(int id) => _sessions.FirstOrDefault(s => s.Id == id);

    public void Add(Session session)
    {
        session.Id = _sessions.Count == 0 ? 1 : _sessions.Max(s => s.Id) + 1;
        _sessions.Add(session);
    }

    public void Update(Session session)
    {
        var existing = GetById(session.Id);
        if (existing != null)
        {
            existing.MovieId = session.MovieId;
            existing.HallNumber = session.HallNumber;
            existing.StartTime = session.StartTime;
            existing.TicketPrice = session.TicketPrice;
        }
    }

    public void Delete(int id)
    {
        var session = GetById(id);
        if (session != null)
            _sessions.Remove(session);
    }
}