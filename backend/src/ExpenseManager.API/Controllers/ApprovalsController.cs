using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Features.Approvals.Commands;
using ExpenseManager.Application.Features.Approvals.Queries;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.DTOs.Approvals;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApprovalsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ApprovalsController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public ApprovalsController(IMediator mediator, ILogger<ApprovalsController> logger, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            throw new InvalidOperationException("Invalid user ID in token");
        }
        return userId;
    }

    [HttpPost("reports/{reportId}/submit")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseReportResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SubmitReport(Guid reportId, [FromBody] SubmitReportRequest? request = null)
    {
        try
        {
            var userId = GetUserId();
            var command = new SubmitReportCommand
            {
                ReportId = reportId,
                UserId = userId,
                Comment = request?.Comment
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to submit report");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting report");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("{reportId}/approve")]
    [Authorize(Roles = "Approver,Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApprovalResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ApproveReport(Guid reportId, [FromBody] ApproveReportRequest? request = null)
    {
        try
        {
            var approverId = GetUserId();
            var command = new ApproveReportCommand
            {
                ReportId = reportId,
                ApproverId = approverId,
                Comment = request?.Comment
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to approve report");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving report");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("{reportId}/reject")]
    [Authorize(Roles = "Approver,Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApprovalResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RejectReport(Guid reportId, [FromBody] RejectReportRequest request)
    {
        try
        {
            var approverId = GetUserId();
            var command = new RejectReportCommand
            {
                ReportId = reportId,
                ApproverId = approverId,
                Comment = request.Comment
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to reject report");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting report");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("reports/{reportId}/reopen")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseReportResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReopenReport(Guid reportId)
    {
        try
        {
            var userId = GetUserId();
            var command = new ReopenReportCommand
            {
                ReportId = reportId,
                UserId = userId
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to reopen report");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reopening report");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("reports/{reportId}/close")]
    [Authorize(Roles = "Approver,Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseReportResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AdminCloseReport(Guid reportId)
    {
        try
        {
            var adminUserId = GetUserId();
            var command = new AdminCloseReportCommand
            {
                ReportId = reportId,
                AdminUserId = adminUserId
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to close report");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error closing report");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("pending")]
    [Authorize(Roles = "Approver,Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PendingApprovalListResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPendingApprovals(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = null)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null)
            {
                return Unauthorized();
            }

            var query = new GetPendingApprovalsQuery
            {
                CompanyId = user.CompanyId,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search,
                StartDate = startDate,
                EndDate = endDate,
                SortBy = sortBy,
                SortOrder = sortOrder
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting pending approvals");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    // The web-admin panel called this route to open the report detail slide-out,
    // but it never existed here — every click 404'd and the panel silently stayed shut.
    [HttpGet("reports/{reportId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReportDetailResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetReportDetail(Guid reportId)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var report = await _unitOfWork.ExpenseReports.GetByIdAsync(reportId, CancellationToken.None);
            if (report == null) return NotFound();

            var isPrivileged = User.IsInRole("Admin") || User.IsInRole("Approver");
            if (!isPrivileged && report.UserId != userId)
            {
                return Forbid();
            }

            if (report.User != null && report.User.CompanyId != user.CompanyId)
            {
                return Forbid();
            }

            var result = await _mediator.Send(new GetApprovalReportDetailQuery { ReportId = reportId });
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting report detail");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    // The Approval rows have always been written on approve/reject — there was just
    // no repository method or endpoint to read them back (data written, unreachable).
    [HttpGet("reports/{reportId}/history")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<ApprovalResponse>))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetApprovalHistory(Guid reportId)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var report = await _unitOfWork.ExpenseReports.GetByIdAsync(reportId, CancellationToken.None);
            if (report == null) return NotFound();

            var isPrivileged = User.IsInRole("Admin") || User.IsInRole("Approver");
            if (!isPrivileged && report.UserId != userId)
            {
                return Forbid();
            }

            if (report.User != null && report.User.CompanyId != user.CompanyId)
            {
                return Forbid();
            }

            var result = await _mediator.Send(new GetApprovalHistoryQuery { ReportId = reportId });
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting approval history");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }
}
