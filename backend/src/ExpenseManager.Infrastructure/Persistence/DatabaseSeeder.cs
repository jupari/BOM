using ExpenseManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using BC = BCrypt.Net.BCrypt;

namespace ExpenseManager.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ExpenseManagerDbContext context, ILogger logger)
    {
        await context.Database.MigrateAsync();

        if (await context.Companies.AnyAsync())
            return;

        var company = new Company
        {
            Id = Guid.NewGuid(),
            Name = "Mi Empresa",
            TaxId = "000-000-000",
            CreatedAt = DateTime.UtcNow
        };

        context.Companies.Add(company);

        var expenseCategories = new[]
        {
            new ExpenseCategory { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "TRANSPORTE",      Label = "Transporte",      Icon = "directions_car",    IsActive = true, CreatedAt = DateTime.UtcNow },
            new ExpenseCategory { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "ALIMENTACION",    Label = "Alimentación",    Icon = "restaurant",        IsActive = true, CreatedAt = DateTime.UtcNow },
            new ExpenseCategory { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "HOSPEDAJE",       Label = "Hospedaje",       Icon = "hotel",             IsActive = true, CreatedAt = DateTime.UtcNow },
            new ExpenseCategory { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "COMUNICACIONES",  Label = "Comunicaciones",  Icon = "phone_in_talk",     IsActive = true, CreatedAt = DateTime.UtcNow },
            new ExpenseCategory { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "PAPELERIA",       Label = "Papelería",       Icon = "edit_note",         IsActive = true, CreatedAt = DateTime.UtcNow },
            new ExpenseCategory { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "REPRESENTACION",  Label = "Representación",  Icon = "handshake",         IsActive = true, CreatedAt = DateTime.UtcNow },
            new ExpenseCategory { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "SALUD",           Label = "Salud",           Icon = "health_and_safety", IsActive = true, CreatedAt = DateTime.UtcNow },
            new ExpenseCategory { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "OTROS",           Label = "Otros",           Icon = "category",          IsActive = true, CreatedAt = DateTime.UtcNow },
        };
        context.ExpenseCategories.AddRange(expenseCategories);

        var customerTypes = new[]
        {
            new CustomerType { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "MAYORISTA",       Label = "Mayorista",       IsActive = true, CreatedAt = DateTime.UtcNow },
            new CustomerType { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "MINORISTA",       Label = "Minorista",       IsActive = true, CreatedAt = DateTime.UtcNow },
            new CustomerType { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "DISTRIBUIDOR",    Label = "Distribuidor",    IsActive = true, CreatedAt = DateTime.UtcNow },
            new CustomerType { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "INSTITUCIONAL",   Label = "Institucional",   IsActive = true, CreatedAt = DateTime.UtcNow },
            new CustomerType { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "GOBIERNO",        Label = "Gobierno",        IsActive = true, CreatedAt = DateTime.UtcNow },
            new CustomerType { Id = Guid.NewGuid(), CompanyId = company.Id, Name = "CONSUMIDOR_FINAL", Label = "Consumidor Final", IsActive = true, CreatedAt = DateTime.UtcNow },
        };
        context.CustomerTypes.AddRange(customerTypes);

        var admin = new User
        {
            Id = Guid.NewGuid(),
            Name = "Administrador",
            Email = "admin@empresa.com",
            PasswordHash = BC.HashPassword("Admin123!"),
            Role = UserRole.Admin,
            CompanyId = company.Id,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var fieldAgent = new User
        {
            Id = Guid.NewGuid(),
            Name = "Agente de Campo",
            Email = "agente@empresa.com",
            PasswordHash = BC.HashPassword("Agent123!"),
            Role = UserRole.FieldAgent,
            CompanyId = company.Id,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(admin, fieldAgent);
        await context.SaveChangesAsync();

        // Seed default role permissions for all web-admin sections
        var rolePermissions = ExpenseManager.Application.Features.Admin.Handlers.GetRolePermissionsQueryHandler
            .BuildDefaults(company.Id);
        context.RolePermissions.AddRange(rolePermissions);
        await context.SaveChangesAsync();

        var categoryA = new ProductCategory { Id = Guid.NewGuid(), Name = "Categoría A", CompanyId = company.Id, IsActive = true, CreatedAt = DateTime.UtcNow };
        var categoryB = new ProductCategory { Id = Guid.NewGuid(), Name = "Categoría B", CompanyId = company.Id, IsActive = true, CreatedAt = DateTime.UtcNow };
        context.ProductCategories.AddRange(categoryA, categoryB);
        await context.SaveChangesAsync();

        var customers = new[]
        {
            new Customer { Id = Guid.NewGuid(), Name = "Cliente Demo A", DocumentNumber = "900.123.456-8", Address = "Calle 10 # 20-30, Bogotá", Phone = "3001234567", Zone = "Norte", Type = "MAYORISTA", CompanyId = company.Id, AssignedAgentId = fieldAgent.Id, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Customer { Id = Guid.NewGuid(), Name = "Cliente Demo B", DocumentNumber = "800.987.654-4", Address = "Carrera 50 # 80-90, Medellín", Phone = "3109876543", Zone = "Sur", Type = "MINORISTA", CompanyId = company.Id, AssignedAgentId = fieldAgent.Id, IsActive = true, CreatedAt = DateTime.UtcNow }
        };

        var products = new[]
        {
            new Product { Id = Guid.NewGuid(), Sku = "PROD-001", Name = "Producto Alpha", Description = "Descripción producto Alpha", Price = 150000, CategoryId = categoryA.Id, Stock = 100, CompanyId = company.Id, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Sku = "PROD-002", Name = "Producto Beta", Description = "Descripción producto Beta", Price = 250000, CategoryId = categoryB.Id, Stock = 50, CompanyId = company.Id, IsActive = true, CreatedAt = DateTime.UtcNow }
        };

        context.Customers.AddRange(customers);
        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        logger.LogInformation("Seed completado. Compañía: {Company} | Admin: {Email} | FieldAgent: {AgentEmail} | Password: Admin123! / Agent123!",
            company.Name, admin.Email, fieldAgent.Email);
    }
}
