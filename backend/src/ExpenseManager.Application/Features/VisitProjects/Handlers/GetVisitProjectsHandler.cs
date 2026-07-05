using MediatR;
using ExpenseManager.Application.DTOs.VisitProjects;
using ExpenseManager.Application.Features.VisitProjects.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.VisitProjects.Handlers;

public class GetVisitProjectsHandler : IRequestHandler<GetVisitProjectsQuery, VisitProjectListResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetVisitProjectsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<VisitProjectListResponse> Handle(GetVisitProjectsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _unitOfWork.VisitProjects.GetByCompanyIdAsync(
            request.CompanyId, request.PageNumber, request.PageSize, request.Status, cancellationToken);

        return new VisitProjectListResponse
        {
            Items = items.Select(p => CreateVisitProjectHandler.MapToResponse(p, p.CreatedByUser?.Name ?? string.Empty)).ToList(),
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
