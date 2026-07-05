namespace ExpenseManager.Application.DTOs.Portfolio;

public class PortfolioPaymentResponse
{
    public Guid Id { get; set; }
    public Guid InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid FieldAgentId { get; set; }
    public string FieldAgentName { get; set; } = string.Empty;
    public Guid? VisitId { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = string.Empty;
    public string? Reference { get; set; }
    public string? EvidenceUrl { get; set; }
    public string? Notes { get; set; }
    public DateTime PaidAt { get; set; }
}

public class RegisterPaymentRequest
{
    public Guid InvoiceId { get; set; }
    public Guid? VisitId { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = string.Empty;
    public string? Reference { get; set; }
    public string? Notes { get; set; }
}
