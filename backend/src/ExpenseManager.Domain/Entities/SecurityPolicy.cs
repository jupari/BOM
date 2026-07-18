namespace ExpenseManager.Domain.Entities;

public enum TwoFactorMode { Disabled = 0, NewDeviceOnly = 1, AlwaysOn = 2 }

public class SecurityPolicy
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Company? Company { get; set; }

    // Contraseña
    public int PasswordMinLength { get; set; } = 8;
    public bool RequireUppercase { get; set; } = true;
    public bool RequireLowercase { get; set; } = true;
    public bool RequireDigit { get; set; } = true;
    public bool RequireSpecialChar { get; set; } = false;
    public int PasswordExpirationDays { get; set; } = 0; // 0 = nunca expira

    // Token
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 7;

    // 2FA (email OTP)
    public TwoFactorMode TwoFactorMode { get; set; } = TwoFactorMode.NewDeviceOnly;
    public int OtpExpirationMinutes { get; set; } = 10;

    // Dispositivo único
    public bool SingleDeviceEnforced { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
