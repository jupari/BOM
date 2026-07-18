namespace ExpenseManager.Application.DTOs.Auth;

public class AuthResponse
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiresAt { get; set; }
    public List<string> EnabledModules { get; set; } = new();

    public bool RequiresTwoFactor { get; set; }
    public Guid? ChallengeId { get; set; }
    public bool MustChangePassword { get; set; }
}
