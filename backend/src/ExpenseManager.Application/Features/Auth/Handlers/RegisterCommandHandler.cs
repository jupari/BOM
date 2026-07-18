using MediatR;
using ExpenseManager.Application.Features.Auth.Commands;
using ExpenseManager.Application.DTOs.Auth;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Application.Services;
using ExpenseManager.Domain.Entities;
using BC = BCrypt.Net.BCrypt;

namespace ExpenseManager.Application.Features.Auth.Handlers;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly ISecurityPolicyService _securityPolicyService;

    public RegisterCommandHandler(IUnitOfWork unitOfWork, ITokenService tokenService, ISecurityPolicyService securityPolicyService)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _securityPolicyService = securityPolicyService;
    }

    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Check if user already exists
        var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
        {
            throw new InvalidOperationException($"User with email {request.Email} already exists");
        }

        // Check if company exists
        var company = await _unitOfWork.Companies.GetByIdAsync(request.CompanyId, cancellationToken);
        if (company == null)
        {
            throw new InvalidOperationException($"Company with id {request.CompanyId} not found");
        }

        var policy = await _securityPolicyService.GetOrCreateAsync(request.CompanyId, cancellationToken);
        var passwordErrors = PasswordPolicyValidator.Validate(request.Password, policy);
        if (passwordErrors.Count > 0)
        {
            throw new InvalidOperationException(string.Join("; ", passwordErrors));
        }

        // Create user with hashed password
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            PasswordHash = BC.HashPassword(request.Password),
            CompanyId = request.CompanyId,
            Role = UserRole.Employee,
            IsActive = true,
            PasswordChangedAt = DateTime.UtcNow
        };

        _unitOfWork.Users.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await AuthTokenIssuer.IssueAsync(_unitOfWork, _tokenService, user, policy, cancellationToken);
    }
}
