using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using ExpenseManager.Application.Common;
using ExpenseManager.Application.Features.Expenses.Commands;
using ExpenseManager.Application.Features.Expenses.Queries;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExpensesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ExpensesController> _logger;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReportService _reportService;
    private readonly IAuditService _auditService;

    public ExpensesController(IMediator mediator, ILogger<ExpensesController> logger, IUnitOfWork unitOfWork, IReportService reportService, IAuditService auditService)
    {
        _mediator = mediator;
        _logger = logger;
        _unitOfWork = unitOfWork;
        _reportService = reportService;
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

    [HttpGet("categories")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<CategoryResponse>))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCategories()
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var categories = await _unitOfWork.ExpenseCategories
                .GetByCompanyIdAsync(user.CompanyId, CancellationToken.None);

            var result = categories
                .Where(c => c.IsActive)
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    CompanyId = c.CompanyId,
                    Name = c.Name,
                    Label = c.Label,
                    Icon = c.Icon,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt
                }).ToList();

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting expense categories");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseListResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetExpenses(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? startDate = null,
        [FromQuery] string? endDate = null,
        [FromQuery] string? categories = null,
        [FromQuery] string? statuses = null,
        [FromQuery] decimal? minAmount = null,
        [FromQuery] decimal? maxAmount = null,
        [FromQuery] Guid? employeeId = null,
        [FromQuery] bool? policyViolationOnly = null,
        [FromQuery] string sortBy = "date",
        [FromQuery] string sortOrder = "desc")
    {
        try
        {
            var userId = GetUserId();
            var isPrivileged = User.IsInRole("Admin") || User.IsInRole("Approver");

            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null)
            {
                return Unauthorized();
            }

            var query = new GetExpensesListQuery
            {
                UserId = userId,
                CompanyId = user.CompanyId,
                IsPrivileged = isPrivileged,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search,
                StartDate = DateTime.TryParse(startDate, out var sd) ? sd : null,
                EndDate = DateTime.TryParse(endDate, out var ed) ? ed : null,
                Categories = categories,
                Statuses = statuses,
                MinAmount = minAmount,
                MaxAmount = maxAmount,
                EmployeeId = employeeId,
                PolicyViolationOnly = policyViolationOnly,
                SortBy = sortBy,
                SortOrder = sortOrder
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting expenses");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    // Reuses GetExpensesListQuery so the export always matches exactly what the
    // table shows — the frontend used to call /expenses/export/excel, a route that
    // never existed here at all (404).
    [HttpGet("export")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ExportExpenses(
        [FromQuery] string? search = null,
        [FromQuery] string? startDate = null,
        [FromQuery] string? endDate = null,
        [FromQuery] string? categories = null,
        [FromQuery] string? statuses = null,
        [FromQuery] decimal? minAmount = null,
        [FromQuery] decimal? maxAmount = null,
        [FromQuery] Guid? employeeId = null,
        [FromQuery] bool? policyViolationOnly = null,
        [FromQuery] string format = "excel")
    {
        try
        {
            var userId = GetUserId();
            var isPrivileged = User.IsInRole("Admin") || User.IsInRole("Approver");

            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null)
            {
                return Unauthorized();
            }

            var query = new GetExpensesListQuery
            {
                UserId = userId,
                CompanyId = user.CompanyId,
                IsPrivileged = isPrivileged,
                PageNumber = 1,
                PageSize = int.MaxValue,
                Search = search,
                StartDate = DateTime.TryParse(startDate, out var sd) ? sd : null,
                EndDate = DateTime.TryParse(endDate, out var ed) ? ed : null,
                Categories = categories,
                Statuses = statuses,
                MinAmount = minAmount,
                MaxAmount = maxAmount,
                EmployeeId = employeeId,
                PolicyViolationOnly = policyViolationOnly,
                SortBy = "date",
                SortOrder = "desc"
            };

            var result = await _mediator.Send(query);
            var normalizedFormat = (format ?? "excel").ToLower() == "csv" ? "csv" : "excel";

            byte[] bytes;
            string contentType;
            string extension;

            if (normalizedFormat == "csv")
            {
                bytes = ExpenseExportFormatter.ToCsv(result.Items);
                contentType = "text/csv";
                extension = "csv";
            }
            else
            {
                bytes = _reportService.GenerateExpenseListExcel(result.Items);
                contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                extension = "xlsx";
            }

            await _auditService.LogAsync(user.CompanyId, user.Id, user.Email, "ExpensesExported",
                entityType: "Expense", details: $"format={normalizedFormat}; count={result.Items.Count}", cancellationToken: CancellationToken.None);

            return File(bytes, contentType, $"Gastos_{DateTime.UtcNow:yyyyMMdd_HHmmss}.{extension}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting expenses");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ExpenseResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateExpense([FromBody] CreateExpenseRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var command = new CreateExpenseCommand
            {
                UserId = userId,
                CompanyId = user.CompanyId,
                ReportId = request.ReportId,
                Category = request.Category,
                Amount = request.Amount,
                Currency = request.Currency,
                ExpenseDate = request.ExpenseDate,
                Description = request.Description,
                KmTraveled = request.KmTraveled,
                OcrDataJson = request.OcrDataJson
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetExpense), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to create expense");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating expense");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetExpense(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var query = new GetExpenseQuery { ExpenseId = id, UserId = userId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Expense not found or access denied");
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting expense");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateExpense(Guid id, [FromBody] UpdateExpenseRequest request)
    {
        try
        {
            var userId = GetUserId();
            var command = new UpdateExpenseCommand
            {
                ExpenseId = id,
                UserId = userId,
                Category = request.Category,
                Amount = request.Amount,
                Currency = request.Currency,
                ExpenseDate = request.ExpenseDate,
                Description = request.Description,
                KmTraveled = request.KmTraveled
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to update expense");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating expense");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteExpense(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var command = new DeleteExpenseCommand { ExpenseId = id, UserId = userId };
            await _mediator.Send(command);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to delete expense");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting expense");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("reports")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ExpenseReportResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateReport([FromBody] CreateExpenseReportRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var adminId = GetUserId();
            var admin = await _unitOfWork.Users.GetByIdAsync(adminId, CancellationToken.None);
            var targetUser = await _unitOfWork.Users.GetByIdAsync(request.UserId, CancellationToken.None);

            if (admin == null || targetUser == null || targetUser.CompanyId != admin.CompanyId)
            {
                return BadRequest(new { error = "El empleado seleccionado no es válido" });
            }

            var command = new CreateExpenseReportCommand
            {
                UserId = request.UserId,
                Title = request.Title,
                PeriodMonth = request.PeriodMonth
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetMyReports), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to create report");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating report");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("reports/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseReportResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetReport(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var report = await _unitOfWork.ExpenseReports.GetByIdAsync(id, CancellationToken.None);

            if (report == null)
            {
                return NotFound(new { error = "Report not found" });
            }

            var isPrivileged = User.IsInRole("Admin") || User.IsInRole("Approver");
            if (report.UserId != userId && !isPrivileged)
            {
                return Unauthorized(new { error = "Report does not belong to the current user" });
            }

            var response = new ExpenseReportResponse
            {
                Id = report.Id,
                UserId = report.UserId,
                EmployeeName = report.User?.Name ?? string.Empty,
                Title = report.Title,
                Status = report.Status.ToString(),
                PeriodMonth = report.PeriodMonth,
                ExpenseCount = report.Expenses.Count,
                TotalAmount = report.Expenses.Sum(e => e.Amount),
                CreatedAt = report.CreatedAt,
                SubmittedAt = report.SubmittedAt,
                Expenses = report.Expenses.Select(e => new ExpenseResponse
                {
                    Id = e.Id,
                    ReportId = e.ReportId,
                    Category = e.Category,
                    Amount = e.Amount,
                    Currency = e.Currency,
                    ExpenseDate = e.ExpenseDate,
                    Description = e.Description,
                    ReceiptUrl = e.ReceiptUrl,
                    KmTraveled = e.KmTraveled,
                    PolicyViolation = e.PolicyViolation,
                    ViolationMessage = e.ViolationMessage,
                    CreatedAt = e.CreatedAt,
                    UpdatedAt = e.UpdatedAt
                }).ToList()
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting report");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("reports")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseReportListResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyReports([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] Guid? userId = null)
    {
        try
        {
            var callerId = GetUserId();
            var targetUserId = callerId;

            if (userId.HasValue && userId.Value != callerId)
            {
                if (!User.IsInRole("Admin") && !User.IsInRole("Approver"))
                {
                    return Forbid();
                }

                var caller = await _unitOfWork.Users.GetByIdAsync(callerId, CancellationToken.None);
                var targetUser = await _unitOfWork.Users.GetByIdAsync(userId.Value, CancellationToken.None);
                if (caller == null || targetUser == null || targetUser.CompanyId != caller.CompanyId)
                {
                    return BadRequest(new { error = "El empleado seleccionado no es válido" });
                }

                targetUserId = userId.Value;
            }

            var query = new GetMyReportsQuery
            {
                UserId = targetUserId,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting reports");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("reports/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseReportResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateReport(Guid id, [FromBody] UpdateExpenseReportRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var userId = GetUserId();
            var command = new UpdateExpenseReportCommand
            {
                ReportId = id,
                UserId = userId,
                IsPrivileged = User.IsInRole("Admin") || User.IsInRole("Approver"),
                Title = request.Title,
                PeriodMonth = request.PeriodMonth
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to update report");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating report");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPatch("reports/{id}/status")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseReportResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ToggleReportStatus(Guid id, [FromBody] ToggleReportStatusRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var userId = GetUserId();
            var command = new ToggleReportStatusCommand
            {
                ReportId = id,
                UserId = userId,
                IsPrivileged = User.IsInRole("Admin") || User.IsInRole("Approver"),
                IsActive = request.IsActive
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to toggle report status");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling report status");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("{id}/receipt")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UploadReceipt(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var files = Request.Form.Files;

            if (files.Count == 0)
            {
                return BadRequest(new { error = "No file provided" });
            }

            var file = files[0];
            const long maxFileSize = 20 * 1024 * 1024;

            if (file.Length > maxFileSize)
            {
                return BadRequest(new { error = "File size exceeds 20MB limit" });
            }

            byte[] fileContent;
            using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                fileContent = ms.ToArray();
            }

            var command = new UploadReceiptCommand
            {
                ExpenseId = id,
                UserId = userId,
                FileContent = fileContent,
                FileName = file.FileName,
                ContentType = file.ContentType
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to upload receipt");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading receipt");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("ocr")]
    [Consumes("multipart/form-data")]
    [EnableRateLimiting("ocr")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OcrExtractResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ExtractOcr()
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var files = Request.Form.Files;

            if (files.Count == 0)
            {
                return BadRequest(new { error = "No image provided" });
            }

            var file = files[0];
            const long maxFileSize = 20 * 1024 * 1024;

            if (file.Length > maxFileSize)
            {
                return BadRequest(new { error = "Image size exceeds 20MB limit" });
            }

            byte[] imageData;
            using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                imageData = ms.ToArray();
            }

            var command = new ExtractOcrCommand
            {
                ImageData = imageData,
                ContentType = file.ContentType,
                CompanyId = user.CompanyId,
                UserId = user.Id
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to extract OCR data");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error extracting OCR data");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("validate-policies")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PolicyValidationResult))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ValidatePolicies([FromBody] CreateExpenseRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null)
            {
                return Unauthorized();
            }

            var command = new ValidatePoliciesCommand
            {
                CompanyId = user.CompanyId,
                Expense = request
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating policies");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("sync/batch")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SyncBatchResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SyncBatchExpenses([FromBody] SyncBatchRequest request)
    {
        try
        {
            var userId = GetUserId();

            if (request.Expenses == null || !request.Expenses.Any())
            {
                return BadRequest(new { error = "No expenses provided" });
            }

            if (request.Expenses.Count > 100)
            {
                return BadRequest(new { error = "Maximum 100 expenses per batch" });
            }

            var command = new SyncBatchExpensesCommand
            {
                UserId = userId,
                Expenses = request.Expenses
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to sync expenses");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing expenses");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }
}
