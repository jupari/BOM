using MediatR;
using ExpenseManager.Application.DTOs.Auth;

namespace ExpenseManager.Application.Features.Auth.Commands;

public class Verify2FACommand : IRequest<AuthResponse>
{
    public Guid ChallengeId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? DeviceId { get; set; }
}
