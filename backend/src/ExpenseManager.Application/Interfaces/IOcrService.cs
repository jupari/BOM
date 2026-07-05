using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Interfaces;

public interface IOcrService
{
    Task<OcrExtractResponse> ExtractAsync(byte[] imageData, CancellationToken cancellationToken = default);
}
