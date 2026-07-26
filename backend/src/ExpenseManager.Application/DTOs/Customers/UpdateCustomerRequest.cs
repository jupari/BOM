namespace ExpenseManager.Application.DTOs.Customers;

public class UpdateCustomerRequest
{
    public string Name { get; set; } = string.Empty;
    public string? DocumentNumber { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? ContactEmail { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? Zone { get; set; }
    public string Type { get; set; } = string.Empty;
    public Guid? AssignedAgentId { get; set; }
    public bool IsActive { get; set; } = true;
}
