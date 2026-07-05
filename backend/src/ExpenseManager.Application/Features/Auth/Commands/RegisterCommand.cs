using MediatR;
using ExpenseManager.Application.DTOs.Auth;

namespace ExpenseManager.Application.Features.Auth.Commands;

public class RegisterCommand : IRequest<AuthResponse>
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public Guid CompanyId { get; set; }
}
