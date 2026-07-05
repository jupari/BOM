using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;

namespace ExpenseManager.API.Hubs;

[Authorize]
public class ExpenseHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst("sub")?.Value;
        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{userId}");
        }
        await base.OnConnectedAsync();
    }

    public async Task NotifyReportStatusChanged(string reportId, string newStatus)
    {
        await Clients.All.SendAsync("ReportStatusChanged", reportId, newStatus);
    }

    public async Task NotifyExpenseApproved(string expenseId)
    {
        await Clients.All.SendAsync("ExpenseApproved", expenseId);
    }

    public async Task NotifyExpenseRejected(string expenseId, string reason)
    {
        await Clients.All.SendAsync("ExpenseRejected", expenseId, reason);
    }
}
