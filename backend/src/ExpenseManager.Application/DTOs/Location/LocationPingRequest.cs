namespace ExpenseManager.Application.DTOs.Location;

public class LocationPingRequest
{
    public Guid FieldSessionId { get; set; }
    public List<LocationPingItem> Pings { get; set; } = new();
}

public class LocationPingItem
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public double? AccuracyMeters { get; set; }
    public double? SpeedMps { get; set; }
    public DateTime RecordedAt { get; set; }
}

public class LocationTrackPointResponse
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public DateTime RecordedAt { get; set; }
}

public class LocationTrackResponse
{
    public Guid AgentId { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public List<LocationTrackPointResponse> Points { get; set; } = new();
}
