namespace ExpenseManager.Domain.Entities;

public class LocationPing
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid FieldAgentId { get; set; }
    public Guid FieldSessionId { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public double? AccuracyMeters { get; set; }
    public double? SpeedMps { get; set; }
    public DateTime RecordedAt { get; set; }
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

    public FieldSession? FieldSession { get; set; }
    public User? FieldAgent { get; set; }
}
