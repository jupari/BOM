namespace ExpenseManager.Domain.Entities;

public class FieldSession
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid FieldAgentId { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public decimal StartLatitude { get; set; }
    public decimal StartLongitude { get; set; }
    public DateTime? EndedAt { get; set; }
    public decimal? EndLatitude { get; set; }
    public decimal? EndLongitude { get; set; }
    public FieldSessionStatus Status { get; set; } = FieldSessionStatus.Open;

    public User? FieldAgent { get; set; }
}

public enum FieldSessionStatus
{
    Open = 0,
    Closed = 1
}
