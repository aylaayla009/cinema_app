namespace CinemaApp.BLL.DTOs;

public class SessionOccupancyDto
{
    public int SessionId { get; set; }
    public string MovieTitle { get; set; } = "";
    public DateTime StartTime { get; set; }
    public int HallNumber { get; set; }
    public int SoldSeats { get; set; }
    public int TotalSeats { get; set; } = 40;
    public double OccupancyPercentage { get; set; }
}