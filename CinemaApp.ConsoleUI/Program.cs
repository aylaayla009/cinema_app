using System.Globalization;
using System.Text;
using CinemaApp.BLL;
using CinemaApp.BLL.DTOs;
using CinemaApp.ConsoleUI;

ConsoleUIHelper.Init();

ConsoleUIHelper.PrintTitle("KİNOTEATR KASSASI - SİSTEMƏ GİRİŞ");
ConsoleUIHelper.PrintOption("1", "Fayl yaddaşı (TXT)");
ConsoleUIHelper.PrintOption("2", "Müvəqqəti yaddaş (InMemory)");

string storageChoice = ConsoleUIHelper.ReadInput("Yaddaş rejimini seçin");
var storage = storageChoice == "2" ? StorageType.InMemory : StorageType.File;

var movieService = CinemaAppServiceFactory.CreateMovieService(storage);
var sessionService = CinemaAppServiceFactory.CreateSessionService(storage);
var ticketService = CinemaAppServiceFactory.CreateTicketService(storage);
var reportService = CinemaAppServiceFactory.CreateReportService(storage);

while (true)
{
    ConsoleUIHelper.PrintTitle("KİNOTEATR KASSASI - ƏSAS MENYU");
    ConsoleUIHelper.PrintOption("1", "Filmlər");
    ConsoleUIHelper.PrintOption("2", "Seanslar");
    ConsoleUIHelper.PrintOption("3", "Bilet kassası");
    ConsoleUIHelper.PrintOption("4", "Hesabatlar");
    ConsoleUIHelper.PrintOption("0", "Çıxış", isDanger: true);

    string choice = ConsoleUIHelper.ReadInput("Seçiminiz");

    if (choice == "0")
    {
        ConsoleUIHelper.PrintSuccess("Sistemdən çıxılır. Yaxşı günlər!");
        break;
    }
    else if (choice == "1") MovieMenu();
    else if (choice == "2") SessionMenu();
    else if (choice == "3") TicketMenu();
    else if (choice == "4") ReportMenu();
    else
    {
        ConsoleUIHelper.PrintError("Yanlış seçim etdiniz!");
        ConsoleUIHelper.WaitKey();
    }
}

void MovieMenu()
{
    while (true)
    {
        ConsoleUIHelper.PrintTitle("FİLMLƏR BÖLMƏSİ");
        ConsoleUIHelper.PrintOption("1", "Filmlərin siyahısı");
        ConsoleUIHelper.PrintOption("2", "Yeni film əlavə et");
        ConsoleUIHelper.PrintOption("3", "Filmi yenilə");
        ConsoleUIHelper.PrintOption("4", "Filmi sil");
        ConsoleUIHelper.PrintOption("5", "Ada görə axtar");
        ConsoleUIHelper.PrintOption("0", "Əsas menyuya qayıt", isDanger: true);

        string choice = ConsoleUIHelper.ReadInput("Seçiminiz");

        if (choice == "0") break;

        try
        {
            switch (choice)
            {
                case "1":
                    ConsoleUIHelper.PrintTitle("FİLMLƏRİN SİYAHISI");
                    PrintMovies();
                    ConsoleUIHelper.WaitKey();
                    break;

                case "2":
                    ConsoleUIHelper.PrintTitle("YENİ FİLM ƏLAVƏ ET");
                    string title = ConsoleUIHelper.ReadInput("Filmin adı");
                    string genre = ConsoleUIHelper.ReadInput("Janr");
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Müddət (dəq)"), out int duration))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Yaş həddi (0, 6, 12, 16, 18)"), out int age))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }

                    movieService.Add(new MovieDto { Title = title, Genre = genre, DurationMinutes = duration, AgeLimit = age });
                    ConsoleUIHelper.PrintSuccess("Film uğurla əlavə olundu!");
                    ConsoleUIHelper.WaitKey();
                    break;

                case "3":
                    ConsoleUIHelper.PrintTitle("FİLMİ YENİLƏ");
                    PrintMovies();
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Yenilənəcək film Id"), out int updId))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    string newTitle = ConsoleUIHelper.ReadInput("Yeni ad");
                    string newGenre = ConsoleUIHelper.ReadInput("Yeni janr");
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Yeni müddət (dəq)"), out int newDur))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Yeni yaş həddi (0, 6, 12, 16, 18)"), out int newAge))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }

                    movieService.Update(new MovieDto { Id = updId, Title = newTitle, Genre = newGenre, DurationMinutes = newDur, AgeLimit = newAge });
                    ConsoleUIHelper.PrintSuccess("Film məlumatları yeniləndi!");
                    ConsoleUIHelper.WaitKey();
                    break;

                case "4":
                    ConsoleUIHelper.PrintTitle("FİLMİ SİL");
                    PrintMovies();
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Silinəcək film Id"), out int delId))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    movieService.Delete(delId);
                    ConsoleUIHelper.PrintSuccess("Film silindi!");
                    ConsoleUIHelper.WaitKey();
                    break;

                case "5":
                    ConsoleUIHelper.PrintTitle("FİLM AXTARIŞI");
                    string kw = ConsoleUIHelper.ReadInput("Axtarış sözü");
                    Console.WriteLine();
                    PrintMovieTable(movieService.SearchByTitle(kw));
                    ConsoleUIHelper.WaitKey();
                    break;

                default:
                    ConsoleUIHelper.PrintError("Yanlış seçim etdiniz!");
                    ConsoleUIHelper.WaitKey();
                    break;
            }
        }
        catch (ArgumentException ex)
        {
            ConsoleUIHelper.PrintError($"Xəta: {ex.Message}");
            ConsoleUIHelper.WaitKey();
        }
    }
}

void PrintMovies() => PrintMovieTable(movieService.GetAll());

void PrintMovieTable(List<MovieDto> movies)
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine($"  {"Id",-4} │ {"Ad",-20} │ {"Janr",-15} │ {"Müddət",-10} │ {"Yaş"}");
    Console.WriteLine("  ─────┼──────────────────────┼─────────────────┼────────────┼─────");
    Console.ResetColor();

    if (movies.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  Heç bir film tapılmadı.");
        Console.ResetColor();
        return;
    }

    foreach (var m in movies)
        Console.WriteLine($"  {m.Id,-4} │ {m.Title,-20} │ {m.Genre,-15} │ {m.DurationMinutes + " dəq",-10} │ {m.AgeLimit}+");
}void SessionMenu()
{
    while (true)
    {
        ConsoleUIHelper.PrintTitle("SEANSLAR BÖLMƏSİ");
        ConsoleUIHelper.PrintOption("1", "Bütün seanslar");
        ConsoleUIHelper.PrintOption("2", "Yeni seans əlavə et");
        ConsoleUIHelper.PrintOption("3", "Seansı yenilə");
        ConsoleUIHelper.PrintOption("4", "Seansı sil");
        ConsoleUIHelper.PrintOption("5", "Bugünkü seanslar");
        ConsoleUIHelper.PrintOption("0", "Əsas menyuya qayıt", isDanger: true);

        string choice = ConsoleUIHelper.ReadInput("Seçiminiz");

        if (choice == "0") break;

        try
        {
            switch (choice)
            {
                case "1":
                    ConsoleUIHelper.PrintTitle("BÜTÜN SEANSLAR");
                    PrintSessions(sessionService.GetAll());
                    ConsoleUIHelper.WaitKey();
                    break;

                case "2":
                    ConsoleUIHelper.PrintTitle("YENİ SEANS ƏLAVƏ ET");
                    PrintMovies();
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Film Id"), out int movieId))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Zal (1-3)"), out int hall))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    if (!DateTime.TryParseExact(ConsoleUIHelper.ReadInput("Başlama (gg.aa.iiii ss:dd)"), "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime start))
                    {
                        ConsoleUIHelper.PrintError("Tarix formatı səhvdir! (Məs: 15.12.2026 19:30)");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    string priceStr = ConsoleUIHelper.ReadInput("Qiymət (AZN)").Replace(',', '.');
                    if (!decimal.TryParse(priceStr, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
                    {
                        ConsoleUIHelper.PrintError("Qiyməti düzgün daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }

                    sessionService.Add(new SessionDto { MovieId = movieId, HallNumber = hall, StartTime = start, TicketPrice = price });
                    ConsoleUIHelper.PrintSuccess("Seans uğurla əlavə olundu!");
                    ConsoleUIHelper.WaitKey();
                    break;

                case "3":
                    ConsoleUIHelper.PrintTitle("SEANSI YENİLƏ");
                    PrintSessions(sessionService.GetAll());
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Yenilənəcək seans Id"), out int updId))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Yeni Film Id"), out int newMovieId))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Yeni Zal (1-3)"), out int newHall))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    if (!DateTime.TryParseExact(ConsoleUIHelper.ReadInput("Yeni Başlama (gg.aa.iiii ss:dd)"), "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime newStart))
                    {
                        ConsoleUIHelper.PrintError("Tarix formatı səhvdir!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    string newPriceStr = ConsoleUIHelper.ReadInput("Yeni qiymət (AZN)").Replace(',', '.');
                    if (!decimal.TryParse(newPriceStr, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal newPrice))
                    {
                        ConsoleUIHelper.PrintError("Qiyməti düzgün daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }

                    sessionService.Update(new SessionDto { Id = updId, MovieId = newMovieId, HallNumber = newHall, StartTime = newStart, TicketPrice = newPrice });
                    ConsoleUIHelper.PrintSuccess("Seans yeniləndi!");
                    ConsoleUIHelper.WaitKey();
                    break;

                case "4":
                    ConsoleUIHelper.PrintTitle("SEANSI SİL");
                    PrintSessions(sessionService.GetAll());
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Silinəcək seans Id"), out int delId))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    sessionService.Delete(delId);
                    ConsoleUIHelper.PrintSuccess("Seans silindi!");
                    ConsoleUIHelper.WaitKey();
                    break;

                case "5":
                    ConsoleUIHelper.PrintTitle("BUGÜNKÜ SEANSLAR");
                    PrintSessions(sessionService.GetTodaySessions());
                    ConsoleUIHelper.WaitKey();
                    break;

                default:
                    ConsoleUIHelper.PrintError("Yanlış seçim etdiniz!");
                    ConsoleUIHelper.WaitKey();
                    break;
            }
        }
        catch (ArgumentException ex)
        {
            ConsoleUIHelper.PrintError($"Xəta: {ex.Message}");
            ConsoleUIHelper.WaitKey();
        }
    }
}

void PrintSessions(List<SessionDto> sessions)
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine($"  {"Id",-4} │ {"Film",-18} │ {"Zal",-6} │ {"Vaxt",-17} │ {"Qiymət",-10} │ {"Yer"}");
    Console.WriteLine("  ─────┼────────────────────┼────────┼───────────────────┼────────────┼───────");
    Console.ResetColor();

    if (sessions.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  Heç bir seans tapılmadı.");
        Console.ResetColor();
        return;
    }

    foreach (var s in sessions)
        Console.WriteLine($"  {s.Id,-4} │ {s.MovieTitle,-18} │ Zal {s.HallNumber,-2} │ {s.StartTime:dd.MM HH:mm}–{s.EndTime:HH:mm} │ {s.TicketPrice,6:F2} AZN │ {s.SoldCount}/40");
}

void TicketMenu()
{
    while (true)
    {
        ConsoleUIHelper.PrintTitle("BİLET KASSASI");
        ConsoleUIHelper.PrintOption("1", "Bilet sat");
        ConsoleUIHelper.PrintOption("2", "Zal xəritəsi (5x8)");
        ConsoleUIHelper.PrintOption("3", "Satılmış biletlər");
        ConsoleUIHelper.PrintOption("4", "Bilet qaytar (ləğv)");
        ConsoleUIHelper.PrintOption("0", "Əsas menyuya qayıt", isDanger: true);

        string choice = ConsoleUIHelper.ReadInput("Seçiminiz");

        if (choice == "0") break;

        try
        {
            switch (choice)
            {
                case "1":
                    ConsoleUIHelper.PrintTitle("BİLET SATIŞI");
                    PrintSessions(sessionService.GetAll());
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Seans Id"), out int sellSessionId))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    PrintSeatMap(sellSessionId);

                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Sıra (1-5)"), out int row))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Yer (1-8)"), out int seat))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    string custName = ConsoleUIHelper.ReadInput("Müştərinin adı");
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Müştərinin yaşı"), out int custAge))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }

                    var sold = ticketService.Sell(new TicketDto
                    {
                        SessionId = sellSessionId,
                        Row = row,
                        Seat = seat,
                        CustomerName = custName,
                        CustomerAge = custAge
                    });

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n  ╔══════════════════════════════════════════════════════╗");
                    Console.WriteLine($"  ║  🎟  BİLET UĞURLA SATILDI!  (#{sold.Id})".PadRight(55) + "║");
                    Console.WriteLine("  ╠══════════════════════════════════════════════════════╣");
                    Console.WriteLine($"  ║  Film  : {sold.MovieTitle}".PadRight(55) + "║");
                    Console.WriteLine($"  ║  Tarix : {sold.SessionStartTime:dd.MM.yyyy HH:mm}  |  Zal {sold.HallNumber}".PadRight(55) + "║");
                    Console.WriteLine($"  ║  Yer   : Sıra {sold.Row}, Yer {sold.Seat}       |  {sold.Price:F2} AZN".PadRight(55) + "║");
                    Console.WriteLine("  ╚══════════════════════════════════════════════════════╝");
                    Console.ResetColor();
                    ConsoleUIHelper.WaitKey();
                    break;

                case "2":
                    ConsoleUIHelper.PrintTitle("ZAL XƏRİTƏSİ (5x8)");
                    PrintSessions(sessionService.GetAll());
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Seans Id"), out int mapSessionId))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    PrintSeatMap(mapSessionId);
                    ConsoleUIHelper.WaitKey();
                    break;

                case "3":
                    ConsoleUIHelper.PrintTitle("SATILMIŞ BİLETLƏR");
                    PrintSessions(sessionService.GetAll());
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Seans Id"), out int listSessionId))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    var tickets = ticketService.GetBySessionId(listSessionId);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine($"  {"Id",-4} │ {"Sıra",-6} │ {"Yer",-6} │ {"Müştəri",-20} │ {"Qiymət"}");
                    Console.WriteLine("  ─────┼────────┼────────┼──────────────────────┼───────────");
                    Console.ResetColor();
                    foreach (var t in tickets)
                        Console.WriteLine($"  {t.Id,-4} │ Sıra {t.Row,-1} │ Yer {t.Seat,-2} │ {t.CustomerName,-20} │ {t.Price:F2} AZN");
                    ConsoleUIHelper.WaitKey();
                    break;

                case "4":
                    ConsoleUIHelper.PrintTitle("BİLET QAYTARMA (LƏĞV)");
                    if (!int.TryParse(ConsoleUIHelper.ReadInput("Bilet Id"), out int refId))
                    {
                        ConsoleUIHelper.PrintError("Tam rəqəm daxil edin!");
                        ConsoleUIHelper.WaitKey();
                        break;
                    }
                    var ticket = ticketService.GetById(refId);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n  Seçilən bilet: #{ticket.Id} | {ticket.MovieTitle} | {ticket.SessionStartTime:dd.MM.yyyy HH:mm} | Sıra {ticket.Row}, Yer {ticket.Seat}");
                    Console.ResetColor();

                    string confirm = ConsoleUIHelper.ReadInput("Qaytarılsın? (b/x)").Trim().ToLower();
                    if (confirm == "b")
                    {
                        ticketService.Refund(refId);
                        ConsoleUIHelper.PrintSuccess($"Bilet qaytarıldı. Sıra {ticket.Row}, yer {ticket.Seat} yenidən boşdur.");
                    }
                    ConsoleUIHelper.WaitKey();
                    break;

                default:
                    ConsoleUIHelper.PrintError("Yanlış seçim etdiniz!");
                    ConsoleUIHelper.WaitKey();
                    break;
            }
        }
        catch (ArgumentException ex)
        {
            ConsoleUIHelper.PrintError($"Xəta: {ex.Message}");
            ConsoleUIHelper.WaitKey();
        }
    }
}

void PrintSeatMap(int sessionId)
{
    var occupied = ticketService.GetOccupiedSeats(sessionId);

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("\n            ╔══════════════════════════╗");
    Console.WriteLine("            ║        [ E K R A N ]       ║");
    Console.WriteLine("            ╚══════════════════════════╝\n");
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("             1   2   3   4   5   6   7   8");

    for (int r = 1; r <= 5; r++)
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write($"  Sıra {r}:   ");
        for (int s = 1; s <= 8; s++)
        {
            if (occupied.Contains((r, s)))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("[X] ");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("[ ] ");
            }
        }
        Console.WriteLine();
    }

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("  [ ] - Boş yer    ");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("[X] - Satılıb");
    Console.ResetColor();
}

void ReportMenu()
{
    while (true)
    {
        ConsoleUIHelper.PrintTitle("HESABATLAR BÖLMƏSİ");
        ConsoleUIHelper.PrintOption("1", "Film üzrə gəlir");
        ConsoleUIHelper.PrintOption("2", "Seans doluluğu");
        ConsoleUIHelper.PrintOption("0", "Əsas menyuya qayıt", isDanger: true);

        string choice = ConsoleUIHelper.ReadInput("Seçiminiz");

        if (choice == "0") break;

        try
        {
            switch (choice)
            {
                case "1":
                    ConsoleUIHelper.PrintTitle("FİLM ÜZRƏ GƏLİR HESABATI");
                    var revenues = reportService.GetRevenueByMovie();
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine($"  {"Film",-22} │ {"Satılan bilet",-15} │ {"Ümumi gəlir"}");
                    Console.WriteLine("  ───────────────────────┼─────────────────┼──────────────");
                    Console.ResetColor();

                    foreach (var r in revenues)
                        Console.WriteLine($"  {r.MovieTitle,-22} │ {r.TicketsSold,-15} │ {r.TotalRevenue,8:F2} AZN");

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("  ───────────────────────┼─────────────────┼──────────────");
                    Console.WriteLine($"  {"CƏMİ",-22} │ {revenues.Sum(r => r.TicketsSold),-15} │ {revenues.Sum(r => r.TotalRevenue),8:F2} AZN");
                    Console.ResetColor();
                    ConsoleUIHelper.WaitKey();
                    break;

                case "2":
                    ConsoleUIHelper.PrintTitle("SEANS DOLULUĞU HESABATI");
                    var occupancies = reportService.GetSessionOccupancy();
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine($"  {"Film",-18} │ {"Tarix",-12} │ {"Zal",-6} │ {"Yer",-7} │ {"Doluluq"}");
                    Console.WriteLine("  ───────────────────┼──────────────┼────────┼─────────┼─────────");
                    Console.ResetColor();

                    foreach (var o in occupancies)
                        Console.WriteLine($"  {o.MovieTitle,-18} │ {o.StartTime:dd.MM HH:mm}  │ Zal {o.HallNumber,-2} │ {o.SoldSeats,2}/{o.TotalSeats,-4} │ {o.OccupancyPercentage:0.#}%");

                    ConsoleUIHelper.WaitKey();
                    break;

                default:
                    ConsoleUIHelper.PrintError("Yanlış seçim etdiniz!");
                    ConsoleUIHelper.WaitKey();
                    break;
            }
        }
        catch (ArgumentException ex)
        {
            ConsoleUIHelper.PrintError($"Xəta: {ex.Message}");
            ConsoleUIHelper.WaitKey();
        }
    }
}