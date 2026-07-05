namespace ExpenseManager.Application.DTOs.Visits;

public class CheckOutRequest
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? Notes { get; set; }
}
