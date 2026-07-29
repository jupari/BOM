using MediatR;
using ExpenseManager.Application.Features.Expenses.Queries;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Expenses.Handlers;

public class GetMyReportsQueryHandler : IRequestHandler<GetMyReportsQuery, ExpenseReportListResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptUrlResolver _urlResolver;

    public GetMyReportsQueryHandler(IUnitOfWork unitOfWork, IReceiptUrlResolver urlResolver)
    {
        _unitOfWork = unitOfWork;
        _urlResolver = urlResolver;
    }

    public async Task<ExpenseReportListResponse> Handle(GetMyReportsQuery request, CancellationToken cancellationToken)
    {
        var reports = await _unitOfWork.ExpenseReports.GetByUserIdAsync(
            request.UserId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var totalCount = await _unitOfWork.ExpenseReports.CountByUserIdAsync(request.UserId, cancellationToken);

        var items = reports.Select(r => new ExpenseReportResponse
        {
            Id = r.Id,
            UserId = r.UserId,
            EmployeeName = r.User?.Name ?? string.Empty,
            Title = r.Title,
            Status = r.Status.ToString(),
            PeriodMonth = r.PeriodMonth,
            ExpenseCount = r.Expenses.Count,
            TotalAmount = r.Expenses.Sum(e => e.Amount),
            CreatedAt = r.CreatedAt,
            SubmittedAt = r.SubmittedAt,
            RejectionComment = r.RejectionComment,
            IsActive = r.IsActive,
            Expenses = r.Expenses.Select(e => new ExpenseResponse
            {
                Id = e.Id,
                ReportId = e.ReportId,
                Category = e.Category,
                Amount = e.Amount,
                Currency = e.Currency,
                ExpenseDate = e.ExpenseDate,
                Description = e.Description,
                ReceiptUrl = _urlResolver.Resolve(e.ReceiptUrl),
                KmTraveled = e.KmTraveled,
                PolicyViolation = e.PolicyViolation,
                ViolationMessage = e.ViolationMessage,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt
            }).ToList()
        }).ToList();

        return new ExpenseReportListResponse
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
