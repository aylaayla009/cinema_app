using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;

namespace CinemaApp.BLL.Services;

public class MovieService
{
    private readonly IMovieRepository _movieRepo;
    private readonly ISessionRepository _sessionRepo;

    public MovieService(IMovieRepository movieRepo, ISessionRepository sessionRepo)
    {
        _movieRepo = movieRepo;
        _sessionRepo = sessionRepo;
    }

    public List<MovieDto> GetAll() => _movieRepo.GetAll().Select(ToDto).ToList();

    public MovieDto GetById(int id)
    {
        var movie = _movieRepo.GetById(id);
        if (movie == null)
            throw new ArgumentException($"{id} nömrəli film tapılmadı");
        return ToDto(movie);
    }

    public void Add(MovieDto dto)
    {
        Validate(dto, isUpdate: false);
        _movieRepo.Add(new Movie
        {
            Title = dto.Title.Trim(),
            Genre = dto.Genre.Trim(),
            DurationMinutes = dto.DurationMinutes,
            AgeLimit = dto.AgeLimit
        });
    }

    public void Update(MovieDto dto)
    {
        var existing = _movieRepo.GetById(dto.Id);
        if (existing == null)
            throw new ArgumentException($"{dto.Id} nömrəli film tapılmadı");

        Validate(dto, isUpdate: true);

        existing.Title = dto.Title.Trim();
        existing.Genre = dto.Genre.Trim();
        existing.DurationMinutes = dto.DurationMinutes;
        existing.AgeLimit = dto.AgeLimit;
        _movieRepo.Update(existing);
    }

    public void Delete(int id)
    {
        if (_movieRepo.GetById(id) == null)
            throw new ArgumentException($"{id} nömrəli film tapılmadı");

        int sessionCount = _sessionRepo.GetAll().Count(s => s.MovieId == id);
        if (sessionCount > 0)
            throw new ArgumentException($"Bu filmin {sessionCount} seansı var, əvvəlcə onları silin");

        _movieRepo.Delete(id);
    }

    public List<MovieDto> SearchByTitle(string keyword)
    {
        return _movieRepo.GetAll()
            .Where(m => m.Title.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase))
            .Select(ToDto)
            .ToList();
    }

    private void Validate(MovieDto dto, bool isUpdate)
    {
        string title = (dto.Title ?? "").Trim();
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Filmin adı boş ola bilməz");

        if (_movieRepo.GetAll().Any(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase) && (!isUpdate || m.Id != dto.Id)))
            throw new ArgumentException($"'{title}' adlı film artıq var");

        if (dto.DurationMinutes < 30 || dto.DurationMinutes > 300)
            throw new ArgumentException("Müddət 30 ilə 300 dəqiqə arasında olmalıdır");

        int[] allowedAges = { 0, 6, 12, 16, 18 };
        if (!allowedAges.Contains(dto.AgeLimit))
            throw new ArgumentException("Yaş həddi 0, 6, 12, 16 və ya 18 olmalıdır");
    }

    private static MovieDto ToDto(Movie m) => new()
    {
        Id = m.Id,
        Title = m.Title,
        Genre = m.Genre,
        DurationMinutes = m.DurationMinutes,
        AgeLimit = m.AgeLimit
    };
}