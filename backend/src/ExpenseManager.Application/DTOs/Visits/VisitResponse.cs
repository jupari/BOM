namespace ExpenseManager.Application.DTOs.Visits;

public class VisitResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal? CustomerLatitude { get; set; }
    public decimal? CustomerLongitude { get; set; }
    public Guid FieldAgentId { get; set; }
    public string FieldAgentName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public Guid? VisitProjectId { get; set; }
    public string? VisitProjectName { get; set; }
    public Guid? AssignedByUserId { get; set; }
    public string? AssignedByUserName { get; set; }
    public DateTime? ScheduledStart { get; set; }
    public DateTime? ScheduledEnd { get; set; }
    public int GeofenceRadiusMeters { get; set; }
    public double? CheckInDistanceMeters { get; set; }
    public bool? CheckInWithinGeofence { get; set; }
    public string ComplianceStatus { get; set; } = string.Empty;
    public DateTime? PlannedAt { get; set; }
    public DateTime? CheckInAt { get; set; }
    public decimal? CheckInLatitude { get; set; }
    public decimal? CheckInLongitude { get; set; }
    public DateTime? CheckOutAt { get; set; }
    public decimal? CheckOutLatitude { get; set; }
    public decimal? CheckOutLongitude { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
