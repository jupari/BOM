using MediatR;
using ExpenseManager.Application.DTOs.Portfolio;

namespace ExpenseManager.Application.Features.Portfolio.Queries;

public class GetPaymentsQuery : IRequest<List<PortfolioPaymentResponse>>
{
    public Guid CompanyId { get; set; }
    public Guid? AgentId { get; set; }
    public Guid? CustomerId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}
