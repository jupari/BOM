using MediatR;
using ExpenseManager.Application.DTOs.Portfolio;
using ExpenseManager.Application.Features.Portfolio.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Portfolio.Handlers;

public class RegisterPaymentHandler : IRequestHandler<RegisterPaymentCommand, PortfolioPaymentResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public RegisterPaymentHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PortfolioPaymentResponse> Handle(RegisterPaymentCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _unitOfWork.Invoices.GetByIdAsync(request.InvoiceId, cancellationToken)
            ?? throw new InvalidOperationException("Invoice not found");

        if (invoice.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Invoice not found");

        if (invoice.Balance <= 0)
            throw new InvalidOperationException("Invoice is already fully paid");

        if (request.Amount <= 0 || request.Amount > invoice.Balance)
            throw new InvalidOperationException($"Payment amount must be between 1 and {invoice.Balance}");

        var payment = new PortfolioPayment
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            InvoiceId = request.InvoiceId,
            CustomerId = invoice.CustomerId,
            FieldAgentId = request.FieldAgentId,
            VisitId = request.VisitId,
            Amount = request.Amount,
            Method = request.Method,
            Reference = request.Reference,
            Notes = request.Notes,
            PaidAt = DateTime.UtcNow
        };

        invoice.Balance -= request.Amount;
        invoice.Status = invoice.Balance == 0 ? InvoiceStatus.Paid : InvoiceStatus.PartiallyPaid;
        invoice.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.PortfolioPayments.Add(payment);
        _unitOfWork.Invoices.Update(invoice);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(payment, invoice.InvoiceNumber,
            invoice.Customer?.Name ?? string.Empty, string.Empty);
    }

    internal static PortfolioPaymentResponse MapToResponse(
        PortfolioPayment p, string invoiceNumber, string customerName, string agentName) => new()
    {
        Id = p.Id,
        InvoiceId = p.InvoiceId,
        InvoiceNumber = invoiceNumber,
        CustomerId = p.CustomerId,
        CustomerName = customerName,
        FieldAgentId = p.FieldAgentId,
        FieldAgentName = agentName,
        VisitId = p.VisitId,
        Amount = p.Amount,
        Method = p.Method.ToString(),
        Reference = p.Reference,
        EvidenceUrl = p.EvidenceUrl,
        Notes = p.Notes,
        PaidAt = p.PaidAt
    };
}
