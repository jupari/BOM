using MediatR;
using ExpenseManager.Application.DTOs.Portfolio;
using ExpenseManager.Application.Features.Portfolio.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Portfolio.Handlers;

public class GetPaymentsHandler : IRequestHandler<GetPaymentsQuery, List<PortfolioPaymentResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPaymentsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<PortfolioPaymentResponse>> Handle(GetPaymentsQuery request, CancellationToken cancellationToken)
    {
        var payments = await _unitOfWork.PortfolioPayments.GetByCompanyIdAsync(
            request.CompanyId, request.AgentId, request.CustomerId,
            request.From, request.To, cancellationToken);

        return payments.Select(p => RegisterPaymentHandler.MapToResponse(
            p,
            p.Invoice?.InvoiceNumber ?? string.Empty,
            p.Customer?.Name ?? string.Empty,
            p.FieldAgent?.Name ?? string.Empty)).ToList();
    }
}
