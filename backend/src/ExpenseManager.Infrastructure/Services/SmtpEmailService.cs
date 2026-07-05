using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Services;

public class SmtpEmailService : IEmailService
{
    private readonly string _host;
    private readonly int _port;
    private readonly string _user;
    private readonly string _password;
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(string host, int port, string user, string password, string fromEmail, string fromName, ILogger<SmtpEmailService> logger)
    {
        _host = host;
        _port = port;
        _user = user;
        _password = password;
        _fromEmail = fromEmail;
        _fromName = fromName;
        _logger = logger;
    }

    public Task<bool> SendAsync(string toEmail, string toName, string subject, string htmlBody, CancellationToken cancellationToken = default)
        => SendAsync(toEmail, toName, subject, htmlBody, Array.Empty<EmailAttachment>(), cancellationToken);

    public async Task<bool> SendAsync(string toEmail, string toName, string subject, string htmlBody, IEnumerable<EmailAttachment> attachments, CancellationToken cancellationToken = default)
    {
        try
        {
            using var client = new SmtpClient(_host, _port)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_user, _password)
            };

            using var message = new MailMessage
            {
                From = new MailAddress(_fromEmail, _fromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            message.To.Add(new MailAddress(toEmail, toName));

            foreach (var attachment in attachments)
            {
                var stream = new MemoryStream(attachment.Content);
                message.Attachments.Add(new Attachment(stream, attachment.FileName, attachment.ContentType));
            }

            await client.SendMailAsync(message, cancellationToken);

            _logger.LogInformation("Email sent successfully to {ToEmail}", toEmail);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending email to {ToEmail}", toEmail);
            return false;
        }
    }
}
