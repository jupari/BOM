using MediatR;
using ExpenseManager.Application.Features.Expenses.Commands;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Expenses.Handlers;

public class ExtractOcrCommandHandler : IRequestHandler<ExtractOcrCommand, OcrExtractResponse>
{
    private readonly IOcrService _ocrService;

    public ExtractOcrCommandHandler(IOcrService ocrService)
    {
        _ocrService = ocrService;
    }

    public async Task<OcrExtractResponse> Handle(ExtractOcrCommand request, CancellationToken cancellationToken)
    {
        if (request.ImageData == null || request.ImageData.Length == 0)
        {
            throw new InvalidOperationException("Image data is required");
        }

        const int maxFileSize = 20 * 1024 * 1024;
        if (request.ImageData.Length > maxFileSize)
        {
            throw new InvalidOperationException("Image size exceeds 20MB limit");
        }

        var result = await _ocrService.ExtractAsync(request.ImageData, cancellationToken);
        return result;
    }
}
