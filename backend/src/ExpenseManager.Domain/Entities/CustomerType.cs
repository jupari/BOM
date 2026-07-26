namespace ExpenseManager.Domain.Entities;

public class CustomerType
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Company? Company { get; set; }
    public string Name { get; set; } = string.Empty;   // código interno, ej: MAYORISTA
    public string Label { get; set; } = string.Empty;  // nombre visible, ej: Mayorista
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
