using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, CategoryResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CategoryResponse> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.ExpenseCategories.GetByIdAsync(request.CategoryId, cancellationToken)
            ?? throw new InvalidOperationException("Categoría no encontrada");

        if (category.CompanyId != request.CompanyId)
        {
            throw new InvalidOperationException("No tiene permisos para modificar esta categoría");
        }

        category.Label = request.Label.Trim();
        category.Icon = request.Icon.Trim();
        category.IsActive = request.IsActive;
        category.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.ExpenseCategories.Update(category);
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
