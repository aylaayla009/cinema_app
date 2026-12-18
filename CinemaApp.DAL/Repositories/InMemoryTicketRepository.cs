using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories.InMemory;

public class InMemoryTicketRepository : ITicketRepository
{
    private static readonly List<Ticket> _tickets = new();

    public List<Ticket> GetAll() => _tickets.ToList();

    public Ticket? GetById(int id) => _tickets.FirstOrDefault(t => t.Id == id);

    public void Add(Ticket ticket)
    {
        ticket.Id = _tickets.Count == 0 ? 1 : _tickets.Max(t => t.Id) + 1;
        _tickets.Add(ticket);
    }

    public void Delete(int id)
    {
        var ticket = GetById(id);
        if (ticket != null)
            _tickets.Remove(ticket);
    }
}