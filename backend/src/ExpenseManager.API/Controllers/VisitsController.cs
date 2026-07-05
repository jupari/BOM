using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Features.Visits.Commands;
using ExpenseManager.Application.Features.Visits.Queries;
using ExpenseManager.Application.DTOs.Visits;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VisitsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<VisitsController> _logger;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFieldHubNotifier _fieldHubNotifier;

    public VisitsController(IMediator mediator, ILogger<VisitsController> logger, IUnitOfWork unitOfWork, IFieldHubNotifier fieldHubNotifier)
    {
        _mediator = mediator;
        _logger = logger;
        _unitOfWork = unitOfWork;
        _fieldHubNotifier = fieldHubNotifier;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            throw new InvalidOperationException("Invalid user ID in token");
        return userId;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VisitListResponse))]
    public async Task<IActionResult> GetVisits(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] Guid? agentId = null,
        [FromQuery] Guid? customerId = null,
        [FromQuery] VisitStatus? status = null,
        [FromQuery] Guid? projectId = null)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            // FieldAgent only sees their own visits
            var effectiveAgentId = user.Role == UserRole.FieldAgent ? userId : agentId;

            var query = new GetVisitsQuery
            {
                CompanyId = user.CompanyId,
                PageNumber = pageNumber,
                PageSize = pageSize,
                AgentId = effectiveAgentId,
                CustomerId = customerId,
                Status = status,
                ProjectId = projectId
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting visits");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("compliance")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VisitComplianceSummaryResponse))]
    public async Task<IActionResult> GetCompliance(
        [FromQuery] Guid? agentId = null,
        [FromQuery] Guid? projectId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var query = new GetVisitComplianceQuery
            {
                CompanyId = user.CompanyId,
                AgentId = agentId,
                ProjectId = projectId,
                From = from,
                To = to
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting visit compliance");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("live")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<VisitResponse>))]
    public async Task<IActionResult> GetLiveVisits()
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var query = new GetLiveVisitsQuery { CompanyId = user.CompanyId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting live visits");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost]
    [Authorize(Roles = "FieldAgent,Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(VisitResponse))]
    public async Task<IActionResult> CreateVisit([FromBody] CreateVisitRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            // Solo Admin/Approver pueden programar visitas para otro asesor
            var targetAgentId = user.Role != UserRole.FieldAgent && request.FieldAgentId.HasValue
                ? request.FieldAgentId.Value
                : userId;

            var command = new CreateVisitCommand
            {
                CompanyId = user.CompanyId,
                FieldAgentId = targetAgentId,
                AssignedByUserId = userId,
                CustomerId = request.CustomerId,
                VisitProjectId = request.VisitProjectId,
                Notes = request.Notes,
                PlannedAt = request.PlannedAt,
                ScheduledStart = request.ScheduledStart,
                ScheduledEnd = request.ScheduledEnd
            };

            var result = await _mediator.Send(command);

            if (targetAgentId != userId)
                await _fieldHubNotifier.NotifyVisitScheduled(user.CompanyId, targetAgentId, result.Id);

            return CreatedAtAction(nameof(GetVisits), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating visit");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("bulk")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(BulkCreateVisitsResponse))]
    public async Task<IActionResult> BulkCreateVisits([FromBody] BulkCreateVisitsRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var command = new BulkCreateVisitsCommand
            {
                CompanyId = user.CompanyId,
                AssignedByUserId = userId,
                VisitProjectId = request.VisitProjectId,
                Visits = request.Visits
            };

            var result = await _mediator.Send(command);
            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error bulk creating visits");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("{id}/assign")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VisitResponse))]
    public async Task<IActionResult> AssignVisit(Guid id, [FromBody] AssignVisitRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var command = new AssignVisitCommand
            {
                VisitId = id,
                CompanyId = user.CompanyId,
                FieldAgentId = request.FieldAgentId,
                ScheduledStart = request.ScheduledStart,
                ScheduledEnd = request.ScheduledEnd,
                VisitProjectId = request.VisitProjectId,
                Notes = request.Notes
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning visit {VisitId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("{id}/cancel")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VisitResponse))]
    public async Task<IActionResult> CancelVisit(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new CancelVisitCommand { VisitId = id, CompanyId = user.CompanyId });
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling visit {VisitId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("{id}/check-in")]
    [Authorize(Roles = "FieldAgent")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VisitResponse))]
    public async Task<IActionResult> CheckIn(Guid id, [FromBody] CheckInRequest request)
    {
        try
        {
            var userId = GetUserId();
            var command = new CheckInCommand
            {
                VisitId = id,
                FieldAgentId = userId,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Notes = request.Notes
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking in visit {VisitId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("{id}/check-out")]
    [Authorize(Roles = "FieldAgent")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VisitResponse))]
    public async Task<IActionResult> CheckOut(Guid id, [FromBody] CheckOutRequest request)
    {
        try
        {
            var userId = GetUserId();
            var command = new CheckOutCommand
            {
                VisitId = id,
                FieldAgentId = userId,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Notes = request.Notes
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking out visit {VisitId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }
}
