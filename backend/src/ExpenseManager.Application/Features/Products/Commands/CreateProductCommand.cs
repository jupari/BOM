using MediatR;
using ExpenseManager.Application.DTOs.Products;

namespace ExpenseManager.Application.Features.Products.Commands;

public class CreateProductCommand : IRequest<ProductResponse>
{
    public Guid CompanyId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public Guid? CategoryId { get; set; }
    public int? Stock { get; set; }
    public bool HasVariants { get; set; } = false;
    public List<string> Options { get; set; } = new();
    public List<CreateProductVariantCommand> Variants { get; set; } = new();
}

public class CreateProductVariantCommand
{
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int? Stock { get; set; }
    public Dictionary<string, string> Attributes { get; set; } = new();
}
