namespace ExpenseManager.Domain.Entities;

public enum EvidenceType
{
    Photo = 0,
    Document = 1,
    Note = 2
}

public class VisitEvidence
{
    public Guid Id { get; set; }
    public Guid VisitId { get; set; }
    public Guid FieldAgentId { get; set; }
    public EvidenceType Type { get; set; } = EvidenceType.Photo;
    public string FileUrl { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public DateTime CapturedAt { get; set; } = DateTime.UtcNow;

    public Visit? Visit { get; set; }
    public User? FieldAgent { get; set; }
}
