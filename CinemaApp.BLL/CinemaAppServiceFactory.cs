using CinemaApp.BLL.Services;
using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Repositories.FileStorage;
using CinemaApp.DAL.Repositories.InMemory;

namespace CinemaApp.BLL;

public static class CinemaAppServiceFactory
{
    private static readonly string BaseFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "CinemaApp");

    private static IMovieRepository GetMovieRepo(StorageType storage) => storage switch
    {
        StorageType.InMemory => new InMemoryMovieRepository(),
        StorageType.File => new FileMovieRepository(Path.Combine(BaseFolder, "movies.txt")),
        _ => throw new ArgumentException($"Naməlum saxlama növü: {storage}")
    };

    private static ISessionRepository GetSessionRepo(StorageType storage) => storage switch
    {
        StorageType.InMemory => new InMemorySessionRepository(),
        StorageType.File => new FileSessionRepository(Path.Combine(BaseFolder, "sessions.txt")),
        _ => throw new ArgumentException($"Naməlum saxlama növü: {storage}")
    };

    private static ITicketRepository GetTicketRepo(StorageType storage) => storage switch
    {
        StorageType.InMemory => new InMemoryTicketRepository(),
        StorageType.File => new FileTicketRepository(Path.Combine(BaseFolder, "tickets.txt")),
        _ => throw new ArgumentException($"Naməlum saxlama növü: {storage}")
    };

    public static MovieService CreateMovieService(StorageType storage = StorageType.File)
    {
        return new MovieService(GetMovieRepo(storage), GetSessionRepo(storage));
    }

    public static SessionService CreateSessionService(StorageType storage = StorageType.File)
    {
        return new SessionService(GetSessionRepo(storage), GetMovieRepo(storage), GetTicketRepo(storage));
    }

    public static TicketService CreateTicketService(StorageType storage = StorageType.File)
    {
        return new TicketService(GetTicketRepo(storage), GetSessionRepo(storage), GetMovieRepo(storage));
    }

    public static ReportService CreateReportService(StorageType storage = StorageType.File)
    {
        return new ReportService(GetMovieRepo(storage), GetSessionRepo(storage), GetTicketRepo(storage));
    }
}