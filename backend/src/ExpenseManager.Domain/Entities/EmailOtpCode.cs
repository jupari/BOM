namespace ExpenseManager.Domain.Entities;

public enum OtpPurpose { TwoFactorLogin = 0, PasswordReset = 1 }

public class EmailOtpCode
{
    public Guid Id { get; set; } // = challengeId devuelto al cliente
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string CodeHash { get; set; } = string.Empty;
    public OtpPurpose Purpose { get; set; }
    public string? PendingDeviceId { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? ConsumedAt { get; set; }
    public int AttemptCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsUsable => ConsumedAt == null && DateTime.UtcNow < ExpiresAt && AttemptCount < 5;
}
