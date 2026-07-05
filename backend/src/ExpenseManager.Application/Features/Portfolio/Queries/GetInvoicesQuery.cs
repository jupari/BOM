using MediatR;
using ExpenseManager.Application.DTOs.Portfolio;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Portfolio.Queries;

public class GetInvoicesQuery : IRequest<InvoiceListResponse>
{
    public Guid CompanyId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Guid? CustomerId { get; set; }
    public InvoiceStatus? Status { get; set; }
}
