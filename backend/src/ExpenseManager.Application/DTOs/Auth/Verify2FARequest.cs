namespace ExpenseManager.Application.DTOs.Auth;

public class Verify2FARequest
{
    public Guid ChallengeId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? DeviceId { get; set; }
}
