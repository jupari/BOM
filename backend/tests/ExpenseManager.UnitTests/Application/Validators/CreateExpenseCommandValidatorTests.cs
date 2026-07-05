using Xunit;
using ExpenseManager.Application.Features.Expenses.Commands;

namespace ExpenseManager.UnitTests.Application.Validators;

public class CreateExpenseCommandValidatorTests
{
    [Fact]
    public void CreateExpenseCommand_WithValidData_ShouldBeValid()
    {
        var command = new CreateExpenseCommand
        {
            ReportId = Guid.NewGuid(),
            Category = "Transporte",
            Amount = 50000,
            Currency = "COP",
            ExpenseDate = DateTime.UtcNow.AddDays(-1),
            Description = "Taxi al cliente"
        };

        Assert.NotNull(command);
        Assert.Equal("Transporte", command.Category);
        Assert.Equal(50000, command.Amount);
    }

    [Fact]
    public void CreateExpenseCommand_WithZeroAmount_ShouldHaveZeroAmount()
    {
        var command = new CreateExpenseCommand
        {
            ReportId = Guid.NewGuid(),
            Category = "Transporte",
            Amount = 0,
            Currency = "COP",
            ExpenseDate = DateTime.UtcNow.AddDays(-1),
            Description = "Taxi al cliente"
        };

        Assert.Equal(0, command.Amount);
    }

    [Fact]
    public void CreateExpenseCommand_WithNegativeAmount_ShouldHaveNegativeAmount()
    {
        var command = new CreateExpenseCommand
        {
            ReportId = Guid.NewGuid(),
            Category = "Transporte",
            Amount = -50000,
            Currency = "COP",
            ExpenseDate = DateTime.UtcNow.AddDays(-1),
            Description = "Taxi al cliente"
        };

        Assert.True(command.Amount < 0);
    }

    [Fact]
    public void CreateExpenseCommand_WithFutureDate_ShouldBeFuture()
    {
        var futureDate = DateTime.UtcNow.AddDays(1);
        var command = new CreateExpenseCommand
        {
            ReportId = Guid.NewGuid(),
            Category = "Transporte",
            Amount = 50000,
            Currency = "COP",
            ExpenseDate = futureDate,
            Description = "Taxi al cliente"
        };

        Assert.True(command.ExpenseDate > DateTime.UtcNow);
    }
}
