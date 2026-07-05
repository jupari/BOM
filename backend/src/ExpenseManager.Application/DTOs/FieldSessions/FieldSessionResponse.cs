namespace ExpenseManager.Application.DTOs.FieldSessions;

public class FieldSessionResponse
{
    public Guid Id { get; set; }
    public Guid FieldAgentId { get; set; }
    public string FieldAgentName { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public decimal StartLatitude { get; set; }
    public decimal StartLongitude { get; set; }
    public DateTime? EndedAt { get; set; }
    public decimal? EndLatitude { get; set; }
    public decimal? EndLongitude { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal? LastLatitude { get; set; }
    public decimal? LastLongitude { get; set; }
    public DateTime? LastLocationAt { get; set; }
}

public class StartFieldSessionRequest
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}

public class EndFieldSessionRequest
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}
