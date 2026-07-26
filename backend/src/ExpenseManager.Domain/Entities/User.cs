namespace ExpenseManager.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string? Phone { get; set; }
    public string? Zone { get; set; }
    public Guid CompanyId { get; set; }
    public Company? Company { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public AppModule EnabledModules { get; set; } = AppModule.All;

    public DateTime? PasswordChangedAt { get; set; }
    public bool MustChangePassword { get; set; } = false;
    public string? DeviceId { get; set; }
    public DateTime? DeviceBoundAt { get; set; }

    public ICollection<ExpenseReport> ExpenseReports { get; set; } = new List<ExpenseReport>();
    public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
    public ICollection<SyncQueue> SyncQueues { get; set; } = new List<SyncQueue>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<EmailOtpCode> OtpCodes { get; set; } = new List<EmailOtpCode>();
}

public enum UserRole
{
    Employee = 0,
    Approver = 1,
    Admin = 2,
    FieldAgent = 3
}

[Flags]
public enum AppModule
{
    None = 0,
    Expenses = 1,
    Visits = 2,
    Customers = 4,
    Orders = 8,
    Portfolio = 16,
    Surveys = 32,
    Products = 64,
    All = Expenses | Visits | Customers | Orders | Portfolio | Surveys | Products
}
