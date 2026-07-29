using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Services;

/// <summary>Safe default when no OCR provider is configured or a configured provider failed to initialize.</summary>
public class NullOcrService : IOcrService
{
    public bool IsAvailable => false;

    public Task<OcrExtractResponse> ExtractAsync(byte[] imageData, string contentType, OcrExtractContext context, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new OcrExtractResponse
        {
            Available = false,
            Provider = "None",
            Warning = "El escaneo automático no está configurado."
        });
    }
}
