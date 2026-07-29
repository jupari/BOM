using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Expenses.Commands;

public class ExtractOcrCommand : IRequest<OcrExtractResponse>
{
    public byte[] ImageData { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = "image/jpeg";
    public Guid CompanyId { get; set; }
    public Guid UserId { get; set; }
}
