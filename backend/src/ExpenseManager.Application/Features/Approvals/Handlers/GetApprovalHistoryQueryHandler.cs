using MediatR;
using ExpenseManager.Application.Features.Approvals.Queries;
using ExpenseManager.Application.DTOs.Approvals;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Approvals.Handlers;

/// <summary>
/// The Approval rows have always been written on approve/reject — there was just
/// no repository method or endpoint to read them back. This is purely additive.
/// </summary>
public class GetApprovalHistoryQueryHandler : IRequestHandler<GetApprovalHistoryQuery, List<ApprovalResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetApprovalHistoryQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ApprovalResponse>> Handle(GetApprovalHistoryQuery request, CancellationToken cancellationToken)
    {
        var approvals = await _unitOfWork.Approvals.GetByReportIdAsync(request.ReportId, cancellationToken);

        return approvals.Select(a => new ApprovalResponse
        {
            Id = a.Id,
            ReportId = a.ReportId,
            ApproverId = a.ApproverId,
            ApproverName = a.Approver?.Name ?? "Unknown",
            Action = a.Action.ToString(),
            Comment = a.Comment,
            CreatedAt = a.CreatedAt
        }).ToList();
    }
}
