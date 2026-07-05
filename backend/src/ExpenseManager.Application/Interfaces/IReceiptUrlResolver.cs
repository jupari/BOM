namespace ExpenseManager.Application.Interfaces;

public interface IReceiptUrlResolver
{
    string? Resolve(string? storedPath);
}
