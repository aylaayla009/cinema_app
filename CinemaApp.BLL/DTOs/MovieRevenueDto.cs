namespace CinemaApp.BLL.DTOs;

public class MovieRevenueDto
{
    public int MovieId { get; set; }
    public string MovieTitle { get; set; } = "";
    public int TicketsSold { get; set; }
    public decimal TotalRevenue { get; set; }
}