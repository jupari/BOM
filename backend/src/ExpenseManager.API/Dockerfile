# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

COPY ["src/ExpenseManager.API/ExpenseManager.API.csproj", "src/ExpenseManager.API/"]
COPY ["src/ExpenseManager.Application/ExpenseManager.Application.csproj", "src/ExpenseManager.Application/"]
COPY ["src/ExpenseManager.Infrastructure/ExpenseManager.Infrastructure.csproj", "src/ExpenseManager.Infrastructure/"]
COPY ["src/ExpenseManager.Domain/ExpenseManager.Domain.csproj", "src/ExpenseManager.Domain/"]

RUN dotnet restore "src/ExpenseManager.API/ExpenseManager.API.csproj"

COPY . .
WORKDIR "/src/src/ExpenseManager.API"
RUN dotnet build "ExpenseManager.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "ExpenseManager.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS final
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 5000
ENTRYPOINT ["dotnet", "ExpenseManager.API.dll"]
