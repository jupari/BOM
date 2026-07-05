using MediatR;
using ExpenseManager.Application.Features.Admin.Queries;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Common;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class GetCompanyUsersQueryHandler : IRequestHandler<GetCompanyUsersQuery, List<UserManagementResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCompanyUsersQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<UserManagementResponse>> Handle(GetCompanyUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Users.GetByCompanyIdAsync(request.CompanyId, request.PageNumber, request.PageSize, cancellationToken);

        return users.Select(u => new UserManagementResponse
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            Role = u.Role.ToString(),
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt,
            EnabledModules = AppModuleConverter.ToList(u.EnabledModules)
        }).ToList();
    }
}
