namespace ExpenseManager.Application.DTOs.Orders;

public class VisitEvidenceResponse
{
    public Guid Id { get; set; }
    public Guid VisitId { get; set; }
    public Guid FieldAgentId { get; set; }
    public string FieldAgentName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public DateTime CapturedAt { get; set; }
}
