namespace ExpenseManager.Application.DTOs.Products;

public class UpdateProductRequest
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public Guid? CategoryId { get; set; }
    public int? Stock { get; set; }
    public bool IsActive { get; set; } = true;
    public bool HasVariants { get; set; } = false;
    public List<string> Options { get; set; } = new();
    public List<UpdateProductVariantRequest> Variants { get; set; } = new();
}

public class UpdateProductVariantRequest
{
    public Guid? Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int? Stock { get; set; }
    public bool IsActive { get; set; } = true;
    public Dictionary<string, string> Attributes { get; set; } = new();
}
