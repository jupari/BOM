using MediatR;
using ExpenseManager.Application.DTOs.Admin;

namespace ExpenseManager.Application.Features.Admin.Commands;

public class UpdateSecurityPolicyCommand : IRequest<SecurityPolicyResponse>
{
    public Guid CompanyId { get; set; }
    public Guid AdminId { get; set; }
    public string AdminEmail { get; set; } = string.Empty;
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
}
