using MediatR;
using ExpenseManager.Application.Features.Admin.Queries;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class GetCustomerTypesQueryHandler : IRequestHandler<GetCustomerTypesQuery, List<CustomerTypeResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCustomerTypesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<CustomerTypeResponse>> Handle(GetCustomerTypesQuery request, CancellationToken cancellationToken)
    {
        var types = await _unitOfWork.CustomerTypes.GetByCompanyIdAsync(request.CompanyId, cancellationToken);

        return types.Select(t => new CustomerTypeResponse
        {
            Id = t.Id,
            CompanyId = t.CompanyId,
            Name = t.Name,
            Label = t.Label,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        }).ToList();
    }
}
