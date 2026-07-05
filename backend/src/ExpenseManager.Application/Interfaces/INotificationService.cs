namespace ExpenseManager.Application.Interfaces;

public interface INotificationService
{
    Task<bool> SendPushAsync(Guid userId, string title, string body, Dictionary<string, string>? data = null, CancellationToken cancellationToken = default);
}
