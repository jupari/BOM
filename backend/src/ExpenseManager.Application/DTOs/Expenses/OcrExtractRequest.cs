namespace ExpenseManager.Application.DTOs.Expenses;

public class OcrExtractRequest
{
    public byte[] ImageData { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = "image/jpeg";
}
