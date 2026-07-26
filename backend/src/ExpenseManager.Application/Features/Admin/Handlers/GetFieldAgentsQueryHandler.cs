using MediatR;
using ExpenseManager.Application.Features.Admin.Queries;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class GetFieldAgentsQueryHandler : IRequestHandler<GetFieldAgentsQuery, FieldAgentListResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetFieldAgentsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<FieldAgentListResponse> Handle(GetFieldAgentsQuery request, CancellationToken cancellationToken)
    {
        var (users, totalCount) = await _unitOfWork.Users.GetByCompanyIdAsync(
            request.CompanyId, request.PageNumber, request.PageSize,
            role: UserRole.FieldAgent, isActive: request.IsActive, zone: request.Zone,
            name: request.Name, email: request.Email,
            cancellationToken: cancellationToken);

        return new FieldAgentListResponse
        {
            Items = users.Select(CreateFieldAgentCommandHandler.MapToResponse).ToList(),
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
