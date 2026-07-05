namespace ExpenseManager.Application.DTOs.Visits;

public class CheckInRequest
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? Notes { get; set; }
}
