using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ExpenseManager.Infrastructure.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ExpenseManagerDbContext>
{
    public ExpenseManagerDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ExpenseManagerDbContext>();

        // Conexión por defecto para migraciones
        var connectionString = "Host=localhost;Port=5432;Database=expensemanager;Username=postgres;Password=postgres";

        optionsBuilder.UseNpgsql(connectionString);

        return new ExpenseManagerDbContext(optionsBuilder.Options);
    }
}
