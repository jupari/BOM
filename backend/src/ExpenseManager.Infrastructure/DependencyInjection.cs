using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Infrastructure.Services;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<ExpenseManagerDbContext>(options =>
            options.UseNpgsql(connectionString)
        );

        // Register services
        services.AddHttpContextAccessor();
        services.AddHttpClient();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IReceiptUrlResolver, ReceiptUrlResolver>();
        services.AddScoped<ISurveyPdfService, SurveyPdfService>();

        var storageProvider = configuration["Storage:Provider"] ?? "Local";

        if (storageProvider.Equals("GoogleCloud", StringComparison.OrdinalIgnoreCase))
        {
            var gcpProjectId = configuration["GoogleCloud:ProjectId"] ?? throw new InvalidOperationException("GoogleCloud:ProjectId not configured");
            var gcsBucketName = configuration["GoogleCloud:StorageBucket"] ?? throw new InvalidOperationException("GoogleCloud:StorageBucket not configured");

            services.AddScoped<IStorageService>(provider =>
            {
                var logger = provider.GetRequiredService<ILogger<GoogleCloudStorageService>>();
                return new GoogleCloudStorageService(gcpProjectId, gcsBucketName, logger);
            });
        }
        else
        {
            var localPath = configuration["Storage:LocalPath"] ?? Path.Combine("wwwroot", "uploads");
            var publicBaseUrl = configuration["Storage:PublicBaseUrl"] ?? throw new InvalidOperationException("Storage:PublicBaseUrl not configured");

            services.AddScoped<IStorageService>(provider =>
            {
                var logger = provider.GetRequiredService<ILogger<LocalFileStorageService>>();
                return new LocalFileStorageService(localPath, publicBaseUrl, logger);
            });
        }

        services.AddScoped<IOcrService, GoogleCloudVisionService>();
        services.AddScoped<IPolicyService, PolicyService>();
        services.AddScoped<ISecurityPolicyService, SecurityPolicyService>();
        services.AddScoped<IAuditService, AuditService>();

        var smtpHost = configuration["Smtp:Host"] ?? throw new InvalidOperationException("Smtp:Host not configured");
        var smtpPort = int.TryParse(configuration["Smtp:Port"], out var parsedPort) ? parsedPort : 587;
        var smtpUser = configuration["Smtp:User"] ?? throw new InvalidOperationException("Smtp:User not configured");
        var smtpPassword = configuration["Smtp:Password"] ?? throw new InvalidOperationException("Smtp:Password not configured");
        var smtpFromEmail = configuration["Smtp:FromEmail"] ?? smtpUser;
        var smtpFromName = configuration["Smtp:FromName"] ?? "Expense Manager";

        services.AddScoped<IEmailService>(provider =>
        {
            var logger = provider.GetRequiredService<ILogger<SmtpEmailService>>();
            return new SmtpEmailService(smtpHost, smtpPort, smtpUser, smtpPassword, smtpFromEmail, smtpFromName, logger);
        });

        services.AddScoped<INotificationService, FirebaseNotificationService>();
        services.AddScoped<IReportService, ReportService>();

        return services;
    }
}
