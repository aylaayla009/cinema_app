using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Interfaces;

namespace CinemaApp.BLL.Services;

public class ReportService
{
    private readonly IMovieRepository _movieRepo;
    private readonly ISessionRepository _sessionRepo;
    private readonly ITicketRepository _ticketRepo;

    public ReportService(IMovieRepository movieRepo, ISessionRepository sessionRepo, ITicketRepository ticketRepo)
    {
        _movieRepo = movieRepo;
        _sessionRepo = sessionRepo;
        _ticketRepo = ticketRepo;
    }

    // F11: Film üzrə gəlir (ən çox qazanan yuxarıda, biletin öz qiymətindən hesablanır)
    public List<MovieRevenueDto> GetRevenueByMovie()
    {
        var movies = _movieRepo.GetAll();
        var sessions = _sessionRepo.GetAll().ToDictionary(s => s.Id, s => s.MovieId);
        var tickets = _ticketRepo.GetAll();

        var ticketsByMovie = tickets
            .Where(t => sessions.ContainsKey(t.SessionId))
            .GroupBy(t => sessions[t.SessionId])
            .ToDictionary(
                g => g.Key,
                g => new { Count = g.Count(), Revenue = g.Sum(t => t.Price) }
            );

        return movies
            .Select(m =>
            {
                ticketsByMovie.TryGetValue(m.Id, out var stats);
                return new MovieRevenueDto
                {
                    MovieId = m.Id,
                    MovieTitle = m.Title,
                    TicketsSold = stats?.Count ?? 0,
                    TotalRevenue = stats?.Revenue ?? 0m
                };
            })
            .OrderByDescending(r => r.TotalRevenue)
            .ThenByDescending(r => r.TicketsSold)
            .ToList();
    }

    // F12: Seans doluluğu (satılıb/40 və faiz)
    public List<SessionOccupancyDto> GetSessionOccupancy()
    {
        var movies = _movieRepo.GetAll().ToDictionary(m => m.Id, m => m.Title);
        var sessions = _sessionRepo.GetAll().OrderBy(s => s.StartTime).ToList();
        var ticketCounts = _ticketRepo.GetAll()
            .GroupBy(t => t.SessionId)
            .ToDictionary(g => g.Key, g => g.Count());

        return sessions.Select(s =>
        {
            int sold = ticketCounts.GetValueOrDefault(s.Id, 0);
            double percent = Math.Round(sold * 100.0 / 40, 1);
            return new SessionOccupancyDto
            {
                SessionId = s.Id,
                MovieTitle = movies.GetValueOrDefault(s.MovieId, "Naməlum film"),
                StartTime = s.StartTime,
                HallNumber = s.HallNumber,
                SoldSeats = sold,
                TotalSeats = 40,
                OccupancyPercentage = percent
            };
        }).ToList();
    }
}