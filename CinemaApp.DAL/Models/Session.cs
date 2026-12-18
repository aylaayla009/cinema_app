namespace CinemaApp.DAL.Models;

public class Session
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int HallNumber { get; set; }
    public DateTime StartTime { get; set; }
    public decimal TicketPrice { get; set; }
}