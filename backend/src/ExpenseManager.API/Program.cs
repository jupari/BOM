using System.Globalization;
using System.Threading.RateLimiting;
using ExpenseManager.Application;
using ExpenseManager.Infrastructure;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.API.Hubs;
using Serilog;
using Microsoft.OpenApi.Models;

// The server OS locale (e.g. es-CO) uses ',' as the decimal separator and '.' as a
// thousands separator. Without this, ASP.NET Core's [FromForm]/[FromQuery] model
// binding parses decimal values like "3.38415" using CultureInfo.CurrentCulture and
// misreads it as 338415, which then overflows numeric(10,6) columns. JSON body
// binding is unaffected (System.Text.Json is always culture-invariant), which is why
// this only showed up on multipart form endpoints (e.g. visit evidence upload).
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.UseSerilog((context, configuration) =>
    configuration
        .MinimumLevel.Information()
        .WriteTo.Console()
        .WriteTo.File("logs/api-.txt", rollingInterval: RollingInterval.Day));

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Expense Manager API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Name = "Authorization",
        Description = "JWT Authorization header using the Bearer scheme."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new List<string>()
        }
    });
});

// CORS — AllowAnyOrigin cannot be combined with AllowCredentials (required by SignalR WebSockets)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .SetIsOriginAllowed(origin =>
            {
                var host = new Uri(origin).Host;
                return host == "localhost" || host == "127.0.0.1" || host == "kontrolcapital-fb0d9.web.app" || host == "app.kontrolcapital.com.co";
            })
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

// Authentication & Authorization
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = "Bearer";
        options.DefaultChallengeScheme = "Bearer";
    })
    .AddJwtBearer("Bearer", options =>
    {
        var key = System.Text.Encoding.UTF8.GetBytes(
            builder.Configuration["JWT:Secret"] ?? throw new InvalidOperationException("JWT:Secret not configured"));

        options.TokenValidationParameters = new()
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = System.Security.Claims.ClaimTypes.Role
        };

        // SignalR sends the token as ?access_token= query param for WebSocket/SSE transports
        options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/api/hubs"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// Metered/billable endpoints (e.g. cloud vision OCR) get a per-user request cap
// so a compromised token or a buggy client can't run up the bill.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("ocr", context =>
    {
        var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? context.Connection.RemoteIpAddress?.ToString()
            ?? "anonymous";
        return RateLimitPartition.GetFixedWindowLimiter(userId, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 30,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        });
    });
});

// MediatR + FluentValidation
builder.Services.AddApplicationServices();

// Infrastructure Services
builder.Services.AddInfrastructureServices(builder.Configuration);

// SignalR
builder.Services.AddSignalR();
builder.Services.AddScoped<ExpenseManager.Application.Interfaces.IFieldHubNotifier, ExpenseManager.API.Services.FieldHubNotifier>();
builder.Services.AddScoped<ExpenseManager.Application.Interfaces.IAnomalyDetectionService, ExpenseManager.Infrastructure.Services.AnomalyDetectionService>();
builder.Services.AddScoped<ExpenseManager.Application.Interfaces.IRouteOptimizationService, ExpenseManager.Infrastructure.Services.RouteOptimizationService>();

builder.Services.AddControllers();

var app = builder.Build();

// Seed database on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ExpenseManagerDbContext>();
    var seedLogger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    await DatabaseSeeder.SeedAsync(db, seedLogger);
}

// Configure the HTTP request pipeline
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
    }
});
app.UseRouting();

app.UseCors("AllowAll");
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Expense Manager API V1"));
}

app.UseAuthentication();
app.UseAuthorization();

// SignalR Hubs
app.MapHub<ExpenseHub>("/api/hubs/expenses");
app.MapHub<FieldHub>("/api/hubs/field");

// Map controllers
app.MapControllers();

app.Run();

public partial class Program { }