namespace ExpenseManager.Application.Interfaces;

public interface IStorageService
{
    Task<string> UploadAsync(string fileName, byte[] fileContent, string contentType, CancellationToken cancellationToken = default);
    Task DeleteAsync(string fileUrl, CancellationToken cancellationToken = default);
}
