using MediatR;
using ExpenseManager.Application.Features.Expenses.Commands;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Expenses.Handlers;

public class UploadReceiptCommandHandler : IRequestHandler<UploadReceiptCommand, ExpenseResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStorageService _storageService;
    private readonly IReceiptUrlResolver _urlResolver;
    private readonly IAuditService _auditService;

    public UploadReceiptCommandHandler(IUnitOfWork unitOfWork, IStorageService storageService, IReceiptUrlResolver urlResolver, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _storageService = storageService;
        _urlResolver = urlResolver;
        _auditService = auditService;
    }

    public async Task<ExpenseResponse> Handle(UploadReceiptCommand request, CancellationToken cancellationToken)
    {
        var expense = await _unitOfWork.Expenses.GetByIdAsync(request.ExpenseId, cancellationToken);
        if (expense == null)
        {
            throw new InvalidOperationException($"Expense with id {request.ExpenseId} not found");
        }

        var report = await _unitOfWork.ExpenseReports.GetByIdAsync(expense.ReportId, cancellationToken);
        if (report == null || report.UserId != request.UserId)
        {
            throw new InvalidOperationException("You don't have permission to upload receipt for this expense");
        }

        var receiptUrl = await _storageService.UploadAsync(request.FileName, request.FileContent, request.ContentType, cancellationToken);

        if (!string.IsNullOrEmpty(expense.ReceiptUrl))
        {
            try
            {
                await _storageService.DeleteAsync(expense.ReceiptUrl, cancellationToken);
            }
            catch
            {
                // Ignore errors when deleting old receipt
            }
        }

        expense.ReceiptUrl = receiptUrl;
        expense.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Expenses.Update(expense);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Supporting-document evidence — the piece "legalización" hinges on.
        if (report.User != null)
        {
            await _auditService.LogAsync(report.User.CompanyId, report.User.Id, report.User.Email, "ReceiptUploaded",
                entityType: "Expense", entityId: expense.Id, cancellationToken: cancellationToken);
        }

        return new ExpenseResponse
        {
            Id = expense.Id,
            ReportId = expense.ReportId,
            Category = expense.Category,
            Amount = expense.Amount,
            Currency = expense.Currency,
            ExpenseDate = expense.ExpenseDate,
            Description = expense.Description,
            ReceiptUrl = _urlResolver.Resolve(expense.ReceiptUrl),
            KmTraveled = expense.KmTraveled,
            CreatedAt = expense.CreatedAt,
            UpdatedAt = expense.UpdatedAt
        };
    }
}
