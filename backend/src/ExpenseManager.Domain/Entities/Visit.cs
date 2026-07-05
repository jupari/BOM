namespace ExpenseManager.Domain.Entities;

public class Visit
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public Guid FieldAgentId { get; set; }
    public Guid CompanyId { get; set; }
    public VisitStatus Status { get; set; } = VisitStatus.Planned;
    public string? Notes { get; set; }

    public Guid? VisitProjectId { get; set; }
    public Guid? AssignedByUserId { get; set; }
    public DateTime? ScheduledStart { get; set; }
    public DateTime? ScheduledEnd { get; set; }

    public int GeofenceRadiusMeters { get; set; } = 150;
    public double? CheckInDistanceMeters { get; set; }
    public bool? CheckInWithinGeofence { get; set; }
    public VisitComplianceStatus ComplianceStatus { get; set; } = VisitComplianceStatus.Pending;

    public DateTime? PlannedAt { get; set; }
    public DateTime? CheckInAt { get; set; }
    public decimal? CheckInLatitude { get; set; }
    public decimal? CheckInLongitude { get; set; }
    public DateTime? CheckOutAt { get; set; }
    public decimal? CheckOutLatitude { get; set; }
    public decimal? CheckOutLongitude { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Customer? Customer { get; set; }
    public User? FieldAgent { get; set; }
    public User? AssignedByUser { get; set; }
    public VisitProject? VisitProject { get; set; }
}

public enum VisitStatus
{
    Planned = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}

public enum VisitComplianceStatus
{
    Pending = 0,
    OnTime = 1,
    Late = 2,
    Missed = 3
}
