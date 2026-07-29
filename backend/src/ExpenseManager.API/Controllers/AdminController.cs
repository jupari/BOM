using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Features.Reports.Queries;
using ExpenseManager.Application.Features.Admin.Queries;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.DTOs.Reports;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminController> _logger;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public AdminController(IMediator mediator, ILogger<AdminController> logger, IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _mediator = mediator;
        _logger = logger;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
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

    [HttpGet("reports/monthly")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GenerateMonthlyReport(
        [FromQuery] Guid? userId,
        [FromQuery] int? year,
        [FromQuery] int? month,
        [FromQuery] string? format = "pdf",
        [FromQuery] string? statuses = null)
    {
        if (!userId.HasValue)
        {
            userId = GetUserId();
        }

        return await GenerateReportFileAsync(userId, year, month, format ?? "pdf", statuses);
    }

    [HttpGet("reports/preview")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReportPreviewResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetReportPreview(
        [FromQuery] int? month,
        [FromQuery] int? year,
        [FromQuery] Guid? employeeId)
    {
        try
        {
            if (!year.HasValue || !month.HasValue || year < 2000 || month < 1 || month > 12)
            {
                return BadRequest(new { error = "Invalid year or month" });
            }

            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null)
            {
                return Unauthorized();
            }

            string? employeeName = null;
            if (employeeId.HasValue)
            {
                var employee = await _unitOfWork.Users.GetByIdAsync(employeeId.Value, CancellationToken.None);
                employeeName = employee?.Name;
            }

            var query = new GetReportPreviewQuery
            {
                EmployeeId = employeeId,
                CompanyId = admin.CompanyId,
                Month = new DateTime(year.Value, month.Value, 1),
                EmployeeName = employeeName
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting report preview");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("reports/generate")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GenerateReport(
        [FromQuery] int? month,
        [FromQuery] int? year,
        [FromQuery] string? format = "EXCEL",
        [FromQuery] Guid? employeeId = null,
        [FromQuery] string? statuses = null)
    {
        return await GenerateReportFileAsync(employeeId, year, month, format ?? "EXCEL", statuses);
    }

    /// <summary>
    /// Shared by reports/monthly and reports/generate — both build the same
    /// GenerateMonthlyReportQuery and stream back the same file, differing only
    /// in their default UserId/format resolution above.
    /// </summary>
    private async Task<IActionResult> GenerateReportFileAsync(Guid? userId, int? year, int? month, string format, string? statusesCsv)
    {
        try
        {
            if (!year.HasValue || !month.HasValue || year < 2000 || month < 1 || month > 12)
            {
                return BadRequest(new { error = "Invalid year or month" });
            }

            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            var company = admin != null ? await _unitOfWork.Companies.GetByIdAsync(admin.CompanyId, CancellationToken.None) : null;

            var reportMonth = new DateTime(year.Value, month.Value, 1);
            var normalizedFormat = format.ToLower() == "pdf" ? "pdf" : "excel";
            var statuses = ParseStatuses(statusesCsv);

            var query = new GenerateMonthlyReportQuery
            {
                UserId = userId,
                CompanyId = admin?.CompanyId ?? Guid.Empty,
                Month = reportMonth,
                Format = normalizedFormat,
                CompanyName = company?.Name,
                Statuses = statuses
            };

            var result = await _mediator.Send(query);

            var contentType = normalizedFormat == "pdf"
                ? "application/pdf"
                : "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var fileName = $"Gastos_{reportMonth:yyyyMM}.{(normalizedFormat == "pdf" ? "pdf" : "xlsx")}";

            if (admin != null)
            {
                await _auditService.LogAsync(admin.CompanyId, admin.Id, admin.Email, "ReportExported",
                    entityType: "ExpenseReport", details: $"format={normalizedFormat}; month={reportMonth:yyyy-MM}; userId={userId}", cancellationToken: CancellationToken.None);
            }

            return File(result, contentType, fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating report");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    private static IEnumerable<ExpenseReportStatus>? ParseStatuses(string? statusesCsv)
    {
        if (string.IsNullOrWhiteSpace(statusesCsv)) return null;

        var parsed = statusesCsv
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(s => Enum.TryParse<ExpenseReportStatus>(s, ignoreCase: true, out var status) ? status : (ExpenseReportStatus?)null)
            .Where(s => s.HasValue)
            .Select(s => s!.Value)
            .ToList();

        return parsed.Count > 0 ? parsed : null;
    }

    [HttpGet("stats/summary")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SummaryStatsResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetSummaryStats(
        [FromQuery] Guid? userId,
        [FromQuery] int? year,
        [FromQuery] int? month)
    {
        try
        {
            if (!year.HasValue || !month.HasValue || year < 2000 || month < 1 || month > 12)
            {
                return BadRequest(new { error = "Invalid year or month" });
            }

            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null)
            {
                return Unauthorized();
            }

            var reportMonth = new DateTime(year.Value, month.Value, 1);

            var query = new GetSummaryStatsQuery
            {
                UserId = userId,
                CompanyId = admin.CompanyId,
                Month = reportMonth
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting summary stats");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("stats/categories")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<CategoryStatsResponse>))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetCategoryStats([FromQuery] int? year, [FromQuery] int? month)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var now = DateTime.UtcNow;
            var targetYear = year ?? now.Year;
            var targetMonth = month ?? now.Month;
            var start = new DateTime(targetYear, targetMonth, 1);
            var end = start.AddMonths(1).AddDays(-1);

            var allReports = await _unitOfWork.ExpenseReports.GetAllByCompanyIdAsync(
                admin.CompanyId, 1, int.MaxValue, CancellationToken.None);

            var expenses = allReports
                .Where(r => r.PeriodMonth >= start && r.PeriodMonth <= end)
                .SelectMany(r => r.Expenses)
                .ToList();

            var total = expenses.Sum(e => e.Amount);

            var result = expenses
                .GroupBy(e => e.Category)
                .Select(g => new CategoryStatsResponse
                {
                    Category = g.Key,
                    Amount = g.Sum(e => e.Amount),
                    Percentage = total > 0 ? Math.Round(g.Sum(e => e.Amount) / total * 100, 1) : 0,
                    ExpenseCount = g.Count()
                })
                .OrderByDescending(c => c.Amount)
                .ToList();

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting category stats");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("stats/monthly-trend")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<MonthlyTrendResponse>))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetMonthlyTrend()
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var now = DateTime.UtcNow;
            var start = new DateTime(now.AddMonths(-5).Year, now.AddMonths(-5).Month, 1);

            var allReports = await _unitOfWork.ExpenseReports.GetAllByCompanyIdAsync(
                admin.CompanyId, 1, int.MaxValue, CancellationToken.None);

            var recentReports = allReports
                .Where(r => r.PeriodMonth >= start)
                .ToList();

            var result = new List<MonthlyTrendResponse>();
            for (int i = 5; i >= 0; i--)
            {
                var target = now.AddMonths(-i);
                var monthStart = new DateTime(target.Year, target.Month, 1);
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);

                var monthReports = recentReports
                    .Where(r => r.PeriodMonth >= monthStart && r.PeriodMonth <= monthEnd)
                    .ToList();

                result.Add(new MonthlyTrendResponse
                {
                    Month = monthStart.ToString("MMM yyyy"),
                    Approved = monthReports
                        .Where(r => r.Status == ExpenseReportStatus.Approved)
                        .SelectMany(r => r.Expenses)
                        .Sum(e => e.Amount),
                    Pending = monthReports
                        .Where(r => r.Status == ExpenseReportStatus.Submitted)
                        .SelectMany(r => r.Expenses)
                        .Sum(e => e.Amount),
                    Rejected = monthReports
                        .Where(r => r.Status == ExpenseReportStatus.Rejected)
                        .SelectMany(r => r.Expenses)
                        .Sum(e => e.Amount)
                });
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting monthly trend");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("policies")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<PolicyResponse>))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPolicies()
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null)
            {
                return Unauthorized();
            }

            var query = new GetCompanyPoliciesQuery { CompanyId = admin.CompanyId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting policies");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("policies")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(PolicyResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreatePolicy([FromBody] CreatePolicyRequest request)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null)
            {
                return Unauthorized();
            }

            var command = new CreatePolicyCommand
            {
                CompanyId = admin.CompanyId,
                AdminUserId = admin.Id,
                AdminEmail = admin.Email,
                Category = request.Category,
                MaxDailyAmount = request.MaxDailyAmount,
                MaxPerExpense = request.MaxPerExpense,
                RequiresReceiptAbove = request.RequiresReceiptAbove
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetPolicies), result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to create policy");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating policy");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("policies/{policyId}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PolicyResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdatePolicy(Guid policyId, [FromBody] UpdatePolicyRequest request)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null)
            {
                return Unauthorized();
            }

            var command = new UpdatePolicyCommand
            {
                PolicyId = policyId,
                CompanyId = admin.CompanyId,
                AdminUserId = admin.Id,
                AdminEmail = admin.Email,
                MaxDailyAmount = request.MaxDailyAmount,
                MaxPerExpense = request.MaxPerExpense,
                RequiresReceiptAbove = request.RequiresReceiptAbove
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to update policy");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating policy");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpDelete("policies/{policyId}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeletePolicy(Guid policyId)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null)
            {
                return Unauthorized();
            }

            var command = new DeletePolicyCommand { PolicyId = policyId, CompanyId = admin.CompanyId, AdminUserId = admin.Id, AdminEmail = admin.Email };
            await _mediator.Send(command);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to delete policy");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting policy");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("users")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserListResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? role = null,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null)
            {
                return Unauthorized();
            }

            UserRole? roleFilter = null;
            if (!string.IsNullOrWhiteSpace(role))
            {
                if (!Enum.TryParse<UserRole>(role, true, out var parsedRole))
                    return BadRequest(new { error = "Invalid role" });
                roleFilter = parsedRole;
            }

            var query = new GetCompanyUsersQuery
            {
                CompanyId = admin.CompanyId,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Role = roleFilter,
                Search = search,
                IsActive = isActive
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting users");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("users/invite")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserManagementResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> InviteUser([FromBody] InviteUserRequest request)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null)
            {
                return Unauthorized();
            }

            var command = new InviteUserCommand
            {
                CompanyId = admin.CompanyId,
                Name = request.Name,
                Email = request.Email,
                Role = request.Role
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to invite user");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inviting user");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("users/{userId}/role")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserManagementResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateUserRole(Guid userId, [FromBody] UpdateUserRoleRequest request)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null)
            {
                return Unauthorized();
            }

            var command = new UpdateUserRoleCommand
            {
                UserId = userId,
                CompanyId = admin.CompanyId,
                Role = request.Role
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to update user role");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user role");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("users/{userId}/modules")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserManagementResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateUserModules(Guid userId, [FromBody] UpdateUserModulesRequest request)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null)
            {
                return Unauthorized();
            }

            var command = new UpdateUserModulesCommand
            {
                UserId = userId,
                CompanyId = admin.CompanyId,
                Modules = request.Modules
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to update user modules");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user modules");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    // ── Field Agents (Vendedores) ────────────────────────────────────────────

    [HttpGet("field-agents")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FieldAgentListResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetFieldAgents(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? name = null,
        [FromQuery] string? email = null,
        [FromQuery] string? zone = null,
        [FromQuery] bool? isActive = null)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var query = new GetFieldAgentsQuery
            {
                CompanyId = user.CompanyId,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Name = name,
                Email = email,
                Zone = zone,
                IsActive = isActive
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting field agents");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("field-agents")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(FieldAgentResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateFieldAgent([FromBody] CreateFieldAgentRequest request)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var command = new CreateFieldAgentCommand
            {
                CompanyId = admin.CompanyId,
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                Zone = request.Zone
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetFieldAgents), result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to create field agent");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating field agent");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("field-agents/{userId}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FieldAgentResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateFieldAgent(Guid userId, [FromBody] UpdateFieldAgentRequest request)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var command = new UpdateFieldAgentCommand
            {
                UserId = userId,
                CompanyId = admin.CompanyId,
                Name = request.Name,
                Phone = request.Phone,
                Zone = request.Zone
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to update field agent");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating field agent");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    // ── Categories ───────────────────────────────────────────────────────────

    [HttpGet("categories")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<CategoryResponse>))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetCategories()
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var query = new GetCategoriesQuery { CompanyId = admin.CompanyId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting categories");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("categories")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(CategoryResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var command = new CreateCategoryCommand
            {
                CompanyId = admin.CompanyId,
                Name = request.Name,
                Label = request.Label,
                Icon = request.Icon
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetCategories), result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to create category");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating category");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("categories/{categoryId}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CategoryResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateCategory(Guid categoryId, [FromBody] UpdateCategoryRequest request)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var command = new UpdateCategoryCommand
            {
                CategoryId = categoryId,
                CompanyId = admin.CompanyId,
                Label = request.Label,
                Icon = request.Icon,
                IsActive = request.IsActive
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to update category");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating category");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpDelete("categories/{categoryId}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteCategory(Guid categoryId)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var command = new DeleteCategoryCommand { CategoryId = categoryId, CompanyId = admin.CompanyId };
            await _mediator.Send(command);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to delete category");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting category");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    // ── Customer Types ───────────────────────────────────────────────────────

    [HttpGet("customer-types")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<CustomerTypeResponse>))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetCustomerTypes()
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var query = new GetCustomerTypesQuery { CompanyId = user.CompanyId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting customer types");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("customer-types")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(CustomerTypeResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateCustomerType([FromBody] CreateCustomerTypeRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var command = new CreateCustomerTypeCommand
            {
                CompanyId = user.CompanyId,
                Name = request.Name,
                Label = request.Label
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetCustomerTypes), result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to create customer type");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating customer type");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("customer-types/{customerTypeId}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerTypeResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateCustomerType(Guid customerTypeId, [FromBody] UpdateCustomerTypeRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var command = new UpdateCustomerTypeCommand
            {
                CustomerTypeId = customerTypeId,
                CompanyId = user.CompanyId,
                Label = request.Label,
                IsActive = request.IsActive
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to update customer type");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating customer type");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    // ── Security Policy ──────────────────────────────────────────────────────

    [HttpGet("security-policy")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SecurityPolicyResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetSecurityPolicy()
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var query = new GetSecurityPolicyQuery { CompanyId = admin.CompanyId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting security policy");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("security-policy")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SecurityPolicyResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateSecurityPolicy([FromBody] UpdateSecurityPolicyRequest request)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var command = new UpdateSecurityPolicyCommand
            {
                CompanyId = admin.CompanyId,
                AdminId = admin.Id,
                AdminEmail = admin.Email,
                PasswordMinLength = request.PasswordMinLength,
                RequireUppercase = request.RequireUppercase,
                RequireLowercase = request.RequireLowercase,
                RequireDigit = request.RequireDigit,
                RequireSpecialChar = request.RequireSpecialChar,
                PasswordExpirationDays = request.PasswordExpirationDays,
                AccessTokenMinutes = request.AccessTokenMinutes,
                RefreshTokenDays = request.RefreshTokenDays,
                TwoFactorMode = request.TwoFactorMode,
                OtpExpirationMinutes = request.OtpExpirationMinutes,
                SingleDeviceEnforced = request.SingleDeviceEnforced
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to update security policy");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating security policy");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    // ── Audit Logs ───────────────────────────────────────────────────────────

    [HttpGet("audit-logs")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuditLogListResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAuditLogs(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? action = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] string? entityType = null,
        [FromQuery] Guid? entityId = null,
        [FromQuery] string? userEmail = null,
        [FromQuery] string? detailsSearch = null)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var query = new GetAuditLogsQuery
            {
                CompanyId = admin.CompanyId,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Action = action,
                From = from,
                To = to,
                EntityType = entityType,
                EntityId = entityId,
                UserEmail = userEmail,
                DetailsSearch = detailsSearch
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting audit logs");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("audit-logs/actions")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<string>))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetDistinctAuditActions()
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var result = await _mediator.Send(new GetDistinctAuditActionsQuery { CompanyId = admin.CompanyId });
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting distinct audit actions");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("users/{userId}/reset-device")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserManagementResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ResetUserDevice(Guid userId)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var command = new ResetUserDeviceCommand { UserId = userId, CompanyId = admin.CompanyId };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to reset user device");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting user device");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("users/{userId}/reset-password")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserManagementResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ResetUserPassword(Guid userId)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var command = new ResetUserPasswordCommand { UserId = userId, CompanyId = admin.CompanyId };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to reset user password");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting user password");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("users/{userId}/deactivate")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserManagementResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeactivateUser(Guid userId)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null)
            {
                return Unauthorized();
            }

            var command = new DeactivateUserCommand { UserId = userId, CompanyId = admin.CompanyId };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to deactivate user");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating user");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("users/{userId}/activate")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserManagementResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ActivateUser(Guid userId)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null)
            {
                return Unauthorized();
            }

            var command = new ActivateUserCommand { UserId = userId, CompanyId = admin.CompanyId };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to activate user");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating user");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    // ── Role Permissions ─────────────────────────────────────────────────────

    [HttpGet("role-permissions")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RolePermissionsResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetRolePermissions()
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            var query = new GetRolePermissionsQuery(admin.CompanyId);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting role permissions");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPatch("role-permissions")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RolePermissionDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateRolePermission([FromBody] UpdateRolePermissionRequest request)
    {
        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            if (admin == null) return Unauthorized();

            if (!Enum.TryParse<UserRole>(request.Role, true, out var role))
                return BadRequest(new { error = "Invalid role" });

            if (string.IsNullOrWhiteSpace(request.Section))
                return BadRequest(new { error = "Section is required" });

            var command = new UpdateRolePermissionCommand(admin.CompanyId, role, request.Section, request.IsEnabled);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating role permission");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }
}
