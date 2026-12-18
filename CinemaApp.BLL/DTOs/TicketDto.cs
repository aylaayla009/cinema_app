namespace CinemaApp.BLL.DTOs;

public class TicketDto
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public string MovieTitle { get; set; } = "";
    public int HallNumber { get; set; }
    public DateTime SessionStartTime { get; set; }
    public int Row { get; set; }
    public int Seat { get; set; }
    public string CustomerName { get; set; } = "";
    public int CustomerAge { get; set; }
    public decimal Price { get; set; }
    public DateTime SoldAt { get; set; }
}