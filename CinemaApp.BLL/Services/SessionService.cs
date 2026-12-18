using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;

namespace CinemaApp.BLL.Services;

public class SessionService
{
    private readonly ISessionRepository _sessionRepo;
    private readonly IMovieRepository _movieRepo;
    private readonly ITicketRepository _ticketRepo;
    private const int CleaningMinutes = 15;

    public SessionService(ISessionRepository sessionRepo, IMovieRepository movieRepo, ITicketRepository ticketRepo)
    {
        _sessionRepo = sessionRepo;
        _movieRepo = movieRepo;
        _ticketRepo = ticketRepo;
    }

    public List<SessionDto> GetAll()
    {
        var movies = _movieRepo.GetAll().ToDictionary(m => m.Id);
        var tickets = _ticketRepo.GetAll();

        return _sessionRepo.GetAll()
            .OrderBy(s => s.StartTime)
            .Select(s =>
            {
                movies.TryGetValue(s.MovieId, out var movie);
                int duration = movie?.DurationMinutes ?? 0;
                return new SessionDto
                {
                    Id = s.Id,
                    MovieId = s.MovieId,
                    MovieTitle = movie?.Title ?? "Naməlum film",
                    MovieAgeLimit = movie?.AgeLimit ?? 0,
                    HallNumber = s.HallNumber,
                    StartTime = s.StartTime,
                    EndTime = s.StartTime.AddMinutes(duration + CleaningMinutes),
                    TicketPrice = s.TicketPrice,
                    SoldCount = tickets.Count(t => t.SessionId == s.Id)
                };
            }).ToList();
    }

    public SessionDto GetById(int id)
    {
        var dto = GetAll().FirstOrDefault(s => s.Id == id);
        if (dto == null)
            throw new ArgumentException($"{id} nömrəli seans tapılmadı");
        return dto;
    }

    public List<SessionDto> GetTodaySessions()
    {
        return GetAll()
            .Where(s => s.StartTime.Date == DateTime.Today)
            .ToList();
    }

    public void Add(SessionDto dto)
    {
        ValidateSession(dto, isUpdate: false);

        _sessionRepo.Add(new Session
        {
            MovieId = dto.MovieId,
            HallNumber = dto.HallNumber,
            StartTime = dto.StartTime,
            TicketPrice = dto.TicketPrice
        });
    }

    public void Update(SessionDto dto)
    {
        var existing = _sessionRepo.GetById(dto.Id);
        if (existing == null)
            throw new ArgumentException($"{dto.Id} nömrəli seans tapılmadı");

        // Q10: Bileti satılmış seansın filmi və ya zalı dəyişdirilə bilməz
        int soldCount = _ticketRepo.GetAll().Count(t => t.SessionId == dto.Id);
        if (soldCount > 0 && (existing.MovieId != dto.MovieId || existing.HallNumber != dto.HallNumber))
            throw new ArgumentException($"Bu seansa {soldCount} bilet satılıb, filmi və ya zalı dəyişdirilə bilməz");

        ValidateSession(dto, isUpdate: true);

        existing.MovieId = dto.MovieId;
        existing.HallNumber = dto.HallNumber;
        existing.StartTime = dto.StartTime;
        existing.TicketPrice = dto.TicketPrice;
        _sessionRepo.Update(existing);
    }

    public void Delete(int id)
    {
        if (_sessionRepo.GetById(id) == null)
            throw new ArgumentException($"{id} nömrəli seans tapılmadı");

        // Q10: Bileti satılmış seans silinə bilməz
        int soldCount = _ticketRepo.GetAll().Count(t => t.SessionId == id);
        if (soldCount > 0)
            throw new ArgumentException($"Bu seansa {soldCount} bilet satılıb");

        _sessionRepo.Delete(id);
    }

    private void ValidateSession(SessionDto dto, bool isUpdate)
    {
        var movie = _movieRepo.GetById(dto.MovieId);
        if (movie == null)
            throw new ArgumentException($"{dto.MovieId} nömrəli film tapılmadı");

        if (dto.HallNumber < 1 || dto.HallNumber > 3)
            throw new ArgumentException("Belə zal yoxdur (yalnız 1, 2 və ya 3)");

        if (dto.TicketPrice <= 0)
            throw new ArgumentException("Qiymət 0-dan böyük olmalıdır");

        if (dto.StartTime <= DateTime.Now)
            throw new ArgumentException("Seans keçmiş vaxtda ola bilməz");

        DateTime newStart = dto.StartTime;
        DateTime newEnd = newStart.AddMinutes(movie.DurationMinutes + CleaningMinutes);

        foreach (var s in _sessionRepo.GetAll())
        {
            if (isUpdate && s.Id == dto.Id) continue;
            if (s.HallNumber != dto.HallNumber) continue;

            var existingMovie = _movieRepo.GetById(s.MovieId);
            int existingDuration = existingMovie?.DurationMinutes ?? 0;

            DateTime existingStart = s.StartTime;
            DateTime existingEnd = existingStart.AddMinutes(existingDuration + CleaningMinutes);

            if (newStart < existingEnd && existingStart < newEnd)
            {
                throw new ArgumentException(
                    $"Zal {dto.HallNumber} bu vaxtda məşğuldur: {existingStart:HH:mm}–{existingEnd:HH:mm} '{existingMovie?.Title}'");
            }
        }
    }
}