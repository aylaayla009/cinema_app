using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;

namespace CinemaApp.BLL.Services;

public class TicketService
{
    private readonly ITicketRepository _ticketRepo;
    private readonly ISessionRepository _sessionRepo;
    private readonly IMovieRepository _movieRepo;

    public TicketService(ITicketRepository ticketRepo, ISessionRepository sessionRepo, IMovieRepository movieRepo)
    {
        _ticketRepo = ticketRepo;
        _sessionRepo = sessionRepo;
        _movieRepo = movieRepo;
    }

    public List<TicketDto> GetBySessionId(int sessionId)
    {
        var session = _sessionRepo.GetById(sessionId);
        if (session == null)
            throw new ArgumentException($"{sessionId} nömrəli seans tapılmadı");

        var movie = _movieRepo.GetById(session.MovieId);

        return _ticketRepo.GetAll()
            .Where(t => t.SessionId == sessionId)
            .Select(t => ToDto(t, session, movie))
            .ToList();
    }

    public TicketDto GetById(int id)
    {
        var ticket = _ticketRepo.GetById(id);
        if (ticket == null)
            throw new ArgumentException($"{id} nömrəli bilet tapılmadı");

        var session = _sessionRepo.GetById(ticket.SessionId);
        var movie = session != null ? _movieRepo.GetById(session.MovieId) : null;
        return ToDto(ticket, session, movie);
    }

    // F7 üçün: Seansın satılmış yerlərini (Row, Seat) qaytarır
    public HashSet<(int Row, int Seat)> GetOccupiedSeats(int sessionId)
    {
        if (_sessionRepo.GetById(sessionId) == null)
            throw new ArgumentException($"{sessionId} nömrəli seans tapılmadı");

        return _ticketRepo.GetAll()
            .Where(t => t.SessionId == sessionId)
            .Select(t => (t.Row, t.Seat))
            .ToHashSet();
    }

    // F8: Bilet sat (Q11–Q15 qaydaları)
    public TicketDto Sell(TicketDto dto)
    {
        var session = _sessionRepo.GetById(dto.SessionId);
        if (session == null)
            throw new ArgumentException($"{dto.SessionId} nömrəli seans tapılmadı");

        // Q11: Bilet yalnız başlamamış seansa satılır
        if (session.StartTime <= DateTime.Now)
            throw new ArgumentException("Seans artıq başlayıb");

        // Q12: Sıra 1–5, yer 1–8
        if (dto.Row < 1 || dto.Row > 5 || dto.Seat < 1 || dto.Seat > 8)
            throw new ArgumentException("Sıra 1–5, yer 1–8 arasında olmalıdır");

        // Q15: Müştərinin adı boş olmamalıdır
        string customerName = (dto.CustomerName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Müştərinin adı boş ola bilməz");

        // Q13: Satılmış yer ikinci dəfə satılmır
        bool isOccupied = _ticketRepo.GetAll().Any(t =>
            t.SessionId == dto.SessionId && t.Row == dto.Row && t.Seat == dto.Seat);
        if (isOccupied)
            throw new ArgumentException($"Sıra {dto.Row}, yer {dto.Seat} artıq satılıb");

        // Q14: Müştərinin yaşı filmin yaş həddindən az ola bilməz
        var movie = _movieRepo.GetById(session.MovieId);
        if (movie != null && dto.CustomerAge < movie.AgeLimit)
            throw new ArgumentException($"Bu film {movie.AgeLimit}+ yaş üçündür");

        var ticket = new Ticket
        {
            SessionId = dto.SessionId,
            Row = dto.Row,
            Seat = dto.Seat,
            CustomerName = customerName,
            Price = session.TicketPrice,
            SoldAt = DateTime.Now
        };

        _ticketRepo.Add(ticket);
        return ToDto(ticket, session, movie);
    }

    // F9: Bileti qaytar (Q16 qaydası)
    public void Refund(int ticketId)
    {
        var ticket = _ticketRepo.GetById(ticketId);
        if (ticket == null)
            throw new ArgumentException($"{ticketId} nömrəli bilet tapılmadı");

        var session = _sessionRepo.GetById(ticket.SessionId);
        // Q16: Seansa ən azı 60 dəqiqə qalmalıdır
        if (session != null && (session.StartTime - DateTime.Now).TotalMinutes < 60)
            throw new ArgumentException("Seansa 60 dəqiqədən az qalıb, bilet qaytarıla bilməz");

        _ticketRepo.Delete(ticketId);
    }

    private static TicketDto ToDto(Ticket t, Session? session, Movie? movie) => new()
    {
        Id = t.Id,
        SessionId = t.SessionId,
        MovieTitle = movie?.Title ?? "Naməlum film",
        HallNumber = session?.HallNumber ?? 0,
        SessionStartTime = session?.StartTime ?? DateTime.MinValue,
        Row = t.Row,
        Seat = t.Seat,
        CustomerName = t.CustomerName,
        Price = t.Price,
        SoldAt = t.SoldAt
    };
}