using MediatR;
using ExpenseManager.Application.Features.Expenses.Commands;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Expenses.Handlers;

public class SyncBatchExpensesCommandHandler : IRequestHandler<SyncBatchExpensesCommand, SyncBatchResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public SyncBatchExpensesCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<SyncBatchResponse> Handle(SyncBatchExpensesCommand request, CancellationToken cancellationToken)
    {
        var response = new SyncBatchResponse();

        if (request.Expenses == null || !request.Expenses.Any())
        {
            return response;
        }

        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null)
            {
                response.Errors.Add("User not found");
                response.FailedCount = request.Expenses.Count;
                return response;
            }

            var currentMonth = DateTime.UtcNow;
            ExpenseReport? draftReport = null;

            foreach (var syncExpense in request.Expenses)
            {
                try
                {
                    var reportId = syncExpense.ReportId;

                    if (reportId == null || reportId == Guid.Empty)
                    {
                        if (draftReport == null)
                        {
                            draftReport = new ExpenseReport
                            {
                                Id = Guid.NewGuid(),
                                UserId = request.UserId,
                                Title = $"Sync {currentMonth:yyyy-MM}",
                                Status = ExpenseReportStatus.Draft,
                                PeriodMonth = currentMonth,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            };

                            _unitOfWork.ExpenseReports.Add(draftReport);
                            await _unitOfWork.SaveChangesAsync(cancellationToken);
                        }

                        reportId = draftReport.Id;
                    }
                    else
                    {
                        var existingReport = await _unitOfWork.ExpenseReports.GetByIdAsync(reportId.Value, cancellationToken);
                        if (existingReport == null || existingReport.UserId != request.UserId)
                        {
                            response.Errors.Add($"Report {reportId} not found or access denied");
                            response.FailedCount++;
                            continue;
                        }

                        if (existingReport.Status != ExpenseReportStatus.Draft)
                        {
                            response.Errors.Add($"Cannot add expenses to report with status {existingReport.Status}");
                            response.FailedCount++;
                            continue;
                        }
                    }

                    var expense = new Expense
                    {
                        Id = Guid.NewGuid(),
                        ReportId = reportId.Value,
                        Category = syncExpense.Category,
                        Amount = syncExpense.Amount,
                        Currency = syncExpense.Currency,
                        ExpenseDate = syncExpense.ExpenseDate,
                        Description = syncExpense.Description ?? string.Empty,
                        KmTraveled = syncExpense.KmTraveled,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    _unitOfWork.Expenses.Add(expense);
                    response.CreatedExpenseIds.Add(expense.Id);
                    response.CreatedCount++;
                }
                catch (Exception ex)
                {
                    response.Errors.Add($"Error creating expense: {ex.Message}");
                    response.FailedCount++;
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            response.Errors.Add($"Sync failed: {ex.Message}");
            response.FailedCount = request.Expenses.Count;
        }

        return response;
    }
}
