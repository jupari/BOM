using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CategoryResponse> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var normalizedName = request.Name.Trim().ToUpperInvariant();

        var existing = await _unitOfWork.ExpenseCategories.GetByNameAsync(request.CompanyId, normalizedName, cancellationToken);
        if (existing != null)
        {
            throw new InvalidOperationException($"Ya existe una categoría con el código '{normalizedName}'");
        }

        var category = new ExpenseCategory
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            Name = normalizedName,
            Label = request.Label.Trim(),
            Icon = request.Icon.Trim(),
            IsActive = true
        };

        _unitOfWork.ExpenseCategories.Add(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CategoryResponse
        {
            Id = category.Id,
            CompanyId = category.CompanyId,
            Name = category.Name,
            Label = category.Label,
            Icon = category.Icon,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }
}
