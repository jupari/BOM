using MediatR;
using ExpenseManager.Application.Features.Admin.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class GetDistinctAuditActionsQueryHandler : IRequestHandler<GetDistinctAuditActionsQuery, List<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetDistinctAuditActionsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<List<string>> Handle(GetDistinctAuditActionsQuery request, CancellationToken cancellationToken)
    {
        return _unitOfWork.AuditLogs.GetDistinctActionsAsync(request.CompanyId, cancellationToken);
    }
}
