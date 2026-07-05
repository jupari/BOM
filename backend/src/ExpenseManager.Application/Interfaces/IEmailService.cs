namespace ExpenseManager.Application.Interfaces;

public record EmailAttachment(string FileName, byte[] Content, string ContentType);

public interface IEmailService
{
    Task<bool> SendAsync(string toEmail, string toName, string subject, string htmlBody, CancellationToken cancellationToken = default);
    Task<bool> SendAsync(string toEmail, string toName, string subject, string htmlBody, IEnumerable<EmailAttachment> attachments, CancellationToken cancellationToken = default);
}
