# Multi-stage build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["ExpenseManager.sln", "./"]
COPY ["src/ExpenseManager.API/ExpenseManager.API.csproj", "src/ExpenseManager.API/"]
COPY ["src/ExpenseManager.Application/ExpenseManager.Application.csproj", "src/ExpenseManager.Application/"]
COPY ["src/ExpenseManager.Domain/ExpenseManager.Domain.csproj", "src/ExpenseManager.Domain/"]
COPY ["src/ExpenseManager.Infrastructure/ExpenseManager.Infrastructure.csproj", "src/ExpenseManager.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "ExpenseManager.sln"

# Copy source code
COPY . .

# Build the application
RUN dotnet build "ExpenseManager.sln" -c Release --no-restore

# Publish the application
RUN dotnet publish "src/ExpenseManager.API/ExpenseManager.API.csproj" -c Release -o /app/publish --no-build

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy published files from build stage
COPY --from=build /app/publish .

# Create non-root user for security
RUN useradd -m -u 1001 appuser && chown -R appuser:appuser /app
USER appuser

# Expose port
EXPOSE 8080

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
    CMD curl -f http://localhost:8080/api/health || exit 1

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Run the application
ENTRYPOINT ["dotnet", "ExpenseManager.API.dll"]
