namespace ExpenseManager.Application.DTOs.Admin;

public class SecurityPolicyResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }

    public int PasswordMinLength { get; set; }
    public bool RequireUppercase { get; set; }
    public bool RequireLowercase { get; set; }
    public bool RequireDigit { get; set; }
    public bool RequireSpecialChar { get; set; }
    public int PasswordExpirationDays { get; set; }

    public int AccessTokenMinutes { get; set; }
    public int RefreshTokenDays { get; set; }

    public string TwoFactorMode { get; set; } = string.Empty;
    public int OtpExpirationMinutes { get; set; }

    public bool SingleDeviceEnforced { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
