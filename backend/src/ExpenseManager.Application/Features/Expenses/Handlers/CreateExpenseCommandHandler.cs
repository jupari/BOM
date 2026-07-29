using MediatR;
using ExpenseManager.Application.Common;
using ExpenseManager.Application.Features.Expenses.Commands;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Expenses.Handlers;

public class CreateExpenseCommandHandler : IRequestHandler<CreateExpenseCommand, ExpenseResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptUrlResolver _urlResolver;
    private readonly IPolicyService _policyService;
    private readonly IAuditService _auditService;

    public CreateExpenseCommandHandler(IUnitOfWork unitOfWork, IReceiptUrlResolver urlResolver, IPolicyService policyService, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _urlResolver = urlResolver;
        _policyService = policyService;
        _auditService = auditService;
    }

    public async Task<ExpenseResponse> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
    {
        // Verify report exists and belongs to user
        var report = await _unitOfWork.ExpenseReports.GetByIdAsync(request.ReportId, cancellationToken);
        if (report == null || report.UserId != request.UserId)
        {
            throw new InvalidOperationException($"Report with id {request.ReportId} not found or does not belong to user");
        }

        // Cannot add expenses to submitted or approved reports
        if (report.Status != ExpenseReportStatus.Draft)
        {
            throw new InvalidOperationException($"Cannot add expenses to a report with status {report.Status}");
        }

        // Validate against company expense policies
        var policyRequest = new CreateExpenseRequest
        {
            ReportId = request.ReportId,
            Category = request.Category,
            Amount = request.Amount,
            Currency = request.Currency,
            ExpenseDate = request.ExpenseDate,
            Description = request.Description,
            KmTraveled = request.KmTraveled
        };
        var validation = await _policyService.ValidateExpenseAsync(request.CompanyId, policyRequest, cancellationToken);
        var allMessages = validation.Warnings.Concat(validation.Errors).ToList();
        var hasViolation = allMessages.Any();

        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            ReportId = request.ReportId,
            Category = request.Category,
            Amount = request.Amount,
            Currency = request.Currency,
            ExpenseDate = DateTime.SpecifyKind(request.ExpenseDate, DateTimeKind.Utc),
            Description = request.Description,
            KmTraveled = request.KmTraveled,
            OcrDataJson = request.OcrDataJson,
            PolicyViolation = hasViolation,
            ViolationMessage = hasViolation ? string.Join("; ", allMessages) : null
        };

        _unitOfWork.Expenses.Add(expense);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (report.User != null)
        {
            await _auditService.LogAsync(request.CompanyId, request.UserId, report.User.Email, "ExpenseCreated",
                entityType: "Expense", entityId: expense.Id,
                details: $"amount={expense.Amount}; category={expense.Category}; reportId={report.Id}",
                cancellationToken: cancellationToken);
        }

        var (merchant, taxAmount) = OcrDataJsonReader.ReadMerchantAndTax(expense.OcrDataJson);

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
            Merchant = merchant,
            TaxAmount = taxAmount,
            PolicyViolation = expense.PolicyViolation,
            ViolationMessage = expense.ViolationMessage,
            CreatedAt = expense.CreatedAt,
            UpdatedAt = expense.UpdatedAt
        };
    }
}
