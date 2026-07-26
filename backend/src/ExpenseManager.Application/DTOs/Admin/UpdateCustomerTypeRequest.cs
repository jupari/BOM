namespace ExpenseManager.Application.DTOs.Admin;

public class UpdateCustomerTypeRequest
{
    public string Label { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
