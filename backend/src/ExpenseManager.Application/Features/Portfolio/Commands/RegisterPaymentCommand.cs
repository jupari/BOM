using MediatR;
using ExpenseManager.Application.DTOs.Portfolio;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Portfolio.Commands;

public class RegisterPaymentCommand : IRequest<PortfolioPaymentResponse>
{
    public Guid CompanyId { get; set; }
    public Guid FieldAgentId { get; set; }
    public Guid InvoiceId { get; set; }
    public Guid? VisitId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
}
