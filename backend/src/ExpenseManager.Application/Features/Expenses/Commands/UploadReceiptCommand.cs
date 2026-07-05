using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Expenses.Commands;

public class UploadReceiptCommand : IRequest<ExpenseResponse>
{
    public Guid ExpenseId { get; set; }
    public Guid UserId { get; set; }
    public byte[] FileContent { get; set; } = Array.Empty<byte>();
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "image/jpeg";
}
