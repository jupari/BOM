using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.ExpenseCategories.GetByIdAsync(request.CategoryId, cancellationToken)
            ?? throw new InvalidOperationException("Categoría no encontrada");

        if (category.CompanyId != request.CompanyId)
        {
            throw new InvalidOperationException("No tiene permisos para eliminar esta categoría");
        }

        _unitOfWork.ExpenseCategories.Delete(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
