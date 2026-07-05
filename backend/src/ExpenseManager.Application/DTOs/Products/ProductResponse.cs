namespace ExpenseManager.Application.DTOs.Products;

public class ProductResponse
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int? Stock { get; set; }
    public bool IsActive { get; set; }
    public bool HasVariants { get; set; }
    public List<string> Options { get; set; } = new();
    public List<ProductVariantResponse> Variants { get; set; } = new();
    public Guid CompanyId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ProductVariantResponse
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int? Stock { get; set; }
    public bool IsActive { get; set; }
    public Dictionary<string, string> Attributes { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
