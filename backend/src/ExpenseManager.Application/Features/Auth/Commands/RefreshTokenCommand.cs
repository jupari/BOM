using MediatR;
using ExpenseManager.Application.DTOs.Auth;

namespace ExpenseManager.Application.Features.Auth.Commands;

public class RefreshTokenCommand : IRequest<AuthResponse>
{
    public string RefreshToken { get; set; } = string.Empty;
    public string? DeviceId { get; set; }
}
