using Xunit;
using Moq;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Features.Expenses.Commands;
using ExpenseManager.Application.Features.Expenses.Handlers;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.UnitTests.Application.Handlers;

public class CreateExpenseCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IReceiptUrlResolver> _mockUrlResolver;
    private readonly Mock<IPolicyService> _mockPolicyService;
    private readonly Mock<IAuditService> _mockAuditService;
    private readonly CreateExpenseCommandHandler _handler;

    public CreateExpenseCommandHandlerTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockUrlResolver = new Mock<IReceiptUrlResolver>();
        _mockPolicyService = new Mock<IPolicyService>();
        _mockAuditService = new Mock<IAuditService>();

        _mockUrlResolver.Setup(r => r.Resolve(It.IsAny<string?>())).Returns((string? s) => s);
        _mockPolicyService
            .Setup(p => p.ValidateExpenseAsync(It.IsAny<Guid>(), It.IsAny<CreateExpenseRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PolicyValidationResult());

        _handler = new CreateExpenseCommandHandler(_mockUnitOfWork.Object, _mockUrlResolver.Object, _mockPolicyService.Object, _mockAuditService.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesExpenseSuccessfully()
    {
        var reportId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var command = new CreateExpenseCommand
        {
            ReportId = reportId,
            Category = "Transporte",
            Amount = 50000,
            Currency = "COP",
            ExpenseDate = DateTime.UtcNow.AddDays(-1),
            Description = "Taxi al cliente",
            UserId = userId
        };

        var mockReport = new ExpenseReport
        {
            Id = reportId,
            UserId = userId,
            Status = ExpenseReportStatus.Draft,
            Expenses = new List<Expense>()
        };

        _mockUnitOfWork.Setup(u => u.ExpenseReports.GetByIdAsync(reportId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockReport);
        _mockUnitOfWork.Setup(u => u.Expenses.Add(It.IsAny<Expense>()));
        _mockUnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("Transporte", result.Category);
        Assert.Equal(50000, result.Amount);
        Assert.Equal("COP", result.Currency);
        _mockUnitOfWork.Verify(u => u.Expenses.Add(It.IsAny<Expense>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ReportNotFound_ThrowsException()
    {
        var reportId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var command = new CreateExpenseCommand
        {
            ReportId = reportId,
            Category = "Transporte",
            Amount = 50000,
            Currency = "COP",
            ExpenseDate = DateTime.UtcNow.AddDays(-1),
            Description = "Taxi al cliente",
            UserId = userId
        };

        _mockUnitOfWork.Setup(u => u.ExpenseReports.GetByIdAsync(reportId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ExpenseReport?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ReportNotDraft_ThrowsException()
    {
        var reportId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var command = new CreateExpenseCommand
        {
            ReportId = reportId,
            Category = "Transporte",
            Amount = 50000,
            Currency = "COP",
            ExpenseDate = DateTime.UtcNow.AddDays(-1),
            Description = "Taxi al cliente",
            UserId = userId
        };

        var mockReport = new ExpenseReport
        {
            Id = reportId,
            UserId = userId,
            Status = ExpenseReportStatus.Submitted,
            Expenses = new List<Expense>()
        };

        _mockUnitOfWork.Setup(u => u.ExpenseReports.GetByIdAsync(reportId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockReport);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_UserNotOwner_ThrowsException()
    {
        var reportId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var command = new CreateExpenseCommand
        {
            ReportId = reportId,
            Category = "Transporte",
            Amount = 50000,
            Currency = "COP",
            ExpenseDate = DateTime.UtcNow.AddDays(-1),
            Description = "Taxi al cliente",
            UserId = userId
        };

        var mockReport = new ExpenseReport
        {
            Id = reportId,
            UserId = otherUserId,
            Status = ExpenseReportStatus.Draft,
            Expenses = new List<Expense>()
        };

        _mockUnitOfWork.Setup(u => u.ExpenseReports.GetByIdAsync(reportId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockReport);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));
    }
}
