using MediatR;
using ExpenseManager.Application.DTOs.Auth;

namespace ExpenseManager.Application.Features.Auth.Commands;

public class LoginCommand : IRequest<AuthResponse>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? DeviceId { get; set; }
    public string ClientType { get; set; } = "web";
}
