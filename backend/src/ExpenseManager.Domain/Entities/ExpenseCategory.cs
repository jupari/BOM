namespace ExpenseManager.Domain.Entities;

public class ExpenseCategory
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Company? Company { get; set; }
    public string Name { get; set; } = string.Empty;   // código interno, ej: TRANSPORTE
    public string Label { get; set; } = string.Empty;  // nombre visible, ej: Transporte
    public string Icon { get; set; } = string.Empty;   // material icon, ej: directions_car
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
