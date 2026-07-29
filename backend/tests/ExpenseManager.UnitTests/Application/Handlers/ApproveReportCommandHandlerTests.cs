using Xunit;
using Moq;
using ExpenseManager.Application.Features.Approvals.Commands;
using ExpenseManager.Application.Features.Approvals.Handlers;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.UnitTests.Application.Handlers;

public class ApproveReportCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IEmailService> _mockEmailService;
    private readonly Mock<INotificationService> _mockNotificationService;
    private readonly Mock<IAuditService> _mockAuditService;
    private readonly ApproveReportCommandHandler _handler;

    public ApproveReportCommandHandlerTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockEmailService = new Mock<IEmailService>();
        _mockNotificationService = new Mock<INotificationService>();
        _mockAuditService = new Mock<IAuditService>();
        _handler = new ApproveReportCommandHandler(_mockUnitOfWork.Object, _mockEmailService.Object, _mockNotificationService.Object, _mockAuditService.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ApprovesReportSuccessfully()
    {
        var reportId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var approverId = Guid.NewGuid();

        var command = new ApproveReportCommand
        {
            ReportId = reportId,
            ApproverId = approverId,
            Comment = "Aprobado"
        };

        var mockReport = new ExpenseReport
        {
            Id = reportId,
            UserId = userId,
            Status = ExpenseReportStatus.Submitted,
            Expenses = new List<Expense>()
        };

        var mockUser = new User
        {
            Id = userId,
            Email = "user@test.com",
            Name = "Test User"
        };

        var mockApprover = new User
        {
            Id = approverId,
            Email = "approver@test.com",
            Name = "Test Approver"
        };

        _mockUnitOfWork.Setup(u => u.ExpenseReports.GetByIdAsync(reportId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockReport);
        _mockUnitOfWork.Setup(u => u.Users.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockUser);
        _mockUnitOfWork.Setup(u => u.Users.GetByIdAsync(approverId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockApprover);
        _mockUnitOfWork.Setup(u => u.Approvals.Add(It.IsAny<Approval>()));
        _mockUnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _mockEmailService.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockNotificationService.Setup(n => n.SendPushAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(reportId, result.ReportId);
        Assert.Equal(approverId, result.ApproverId);
        Assert.Equal("Approved", result.Action);
        _mockUnitOfWork.Verify(u => u.Approvals.Add(It.IsAny<Approval>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ReportNotFound_ThrowsException()
    {
        var reportId = Guid.NewGuid();
        var approverId = Guid.NewGuid();

        var command = new ApproveReportCommand
        {
            ReportId = reportId,
            ApproverId = approverId,
            Comment = "Aprobado"
        };

        _mockUnitOfWork.Setup(u => u.ExpenseReports.GetByIdAsync(reportId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ExpenseReport?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ReportNotSubmitted_ThrowsException()
    {
        var reportId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var approverId = Guid.NewGuid();

        var command = new ApproveReportCommand
        {
            ReportId = reportId,
            ApproverId = approverId,
            Comment = "Aprobado"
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

        await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));
    }
}
