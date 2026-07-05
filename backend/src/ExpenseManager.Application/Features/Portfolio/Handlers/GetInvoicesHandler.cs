using MediatR;
using ExpenseManager.Application.DTOs.Portfolio;
using ExpenseManager.Application.Features.Portfolio.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Portfolio.Handlers;

public class GetInvoicesHandler : IRequestHandler<GetInvoicesQuery, InvoiceListResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetInvoicesHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<InvoiceListResponse> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount, totalBalance) = await _unitOfWork.Invoices.GetByCompanyIdAsync(
            request.CompanyId, request.PageNumber, request.PageSize,
            request.CustomerId, request.Status, cancellationToken);

        return new InvoiceListResponse
        {
            Items = items.Select(i => new InvoiceResponse
            {
                Id = i.Id,
                CustomerId = i.CustomerId,
                CustomerName = i.Customer?.Name ?? string.Empty,
                InvoiceNumber = i.InvoiceNumber,
                Amount = i.Amount,
                Balance = i.Balance,
                Status = i.Status.ToString(),
                IssuedAt = i.IssuedAt,
                DueAt = i.DueAt,
                Notes = i.Notes,
                CreatedAt = i.CreatedAt
            }).ToList(),
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalBalance = totalBalance
        };
    }
}
