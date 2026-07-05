using MediatR;
using ExpenseManager.Application.Features.Admin.Queries;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, List<CategoryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCategoriesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<CategoryResponse>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _unitOfWork.ExpenseCategories.GetByCompanyIdAsync(request.CompanyId, cancellationToken);

        return categories.Select(c => new CategoryResponse
        {
            Id = c.Id,
            CompanyId = c.CompanyId,
            Name = c.Name,
            Label = c.Label,
            Icon = c.Icon,
            IsActive = c.IsActive,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        }).ToList();
    }
}
