namespace ExpenseManager.Domain.Entities;

public enum PaymentMethod
{
    Cash = 0,
    Check = 1,
    Transfer = 2
}

public class PortfolioPayment
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid InvoiceId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid FieldAgentId { get; set; }
    public Guid? VisitId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public string? Reference { get; set; }
    public string? EvidenceUrl { get; set; }
    public string? Notes { get; set; }
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;

    public Invoice? Invoice { get; set; }
    public Customer? Customer { get; set; }
    public User? FieldAgent { get; set; }
    public Visit? Visit { get; set; }
}
