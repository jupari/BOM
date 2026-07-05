using MediatR;
using ExpenseManager.Application.Features.Expenses.Commands;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Expenses.Handlers;

public class UpdateExpenseReportCommandHandler : IRequestHandler<UpdateExpenseReportCommand, ExpenseReportResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptUrlResolver _urlResolver;

    public UpdateExpenseReportCommandHandler(IUnitOfWork unitOfWork, IReceiptUrlResolver urlResolver)
    {
        _unitOfWork = unitOfWork;
        _urlResolver = urlResolver;
    }

    public async Task<ExpenseReportResponse> Handle(UpdateExpenseReportCommand request, CancellationToken cancellationToken)
    {
        var report = await _unitOfWork.ExpenseReports.GetByIdAsync(request.ReportId, cancellationToken);

        if (report == null)
        {
            throw new InvalidOperationException($"Report with id {request.ReportId} not found");
        }

        if (report.UserId != request.UserId && !request.IsPrivileged)
        {
            throw new InvalidOperationException("Report does not belong to the current user");
        }

        if (report.Status != ExpenseManager.Domain.Entities.ExpenseReportStatus.Draft)
        {
            throw new InvalidOperationException("Only draft reports can be updated");
        }

        report.Title = request.Title;
        report.PeriodMonth = request.PeriodMonth;
        report.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.ExpenseReports.Update(report);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ExpenseReportResponse
        {
            Id = report.Id,
            UserId = report.UserId,
            EmployeeName = report.User?.Name ?? string.Empty,
            Title = report.Title,
            Status = report.Status.ToString(),
            PeriodMonth = report.PeriodMonth,
            ExpenseCount = report.Expenses.Count,
            TotalAmount = report.Expenses.Sum(e => e.Amount),
            CreatedAt = report.CreatedAt,
            SubmittedAt = report.SubmittedAt,
            IsActive = report.IsActive,
            Expenses = report.Expenses.Select(e => new ExpenseResponse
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
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt
            }).ToList()
        };
    }
}
