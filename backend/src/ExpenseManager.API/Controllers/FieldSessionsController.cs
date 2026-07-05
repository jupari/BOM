using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Features.FieldSessions.Commands;
using ExpenseManager.Application.Features.FieldSessions.Queries;
using ExpenseManager.Application.DTOs.FieldSessions;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FieldSessionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<FieldSessionsController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public FieldSessionsController(IMediator mediator, ILogger<FieldSessionsController> logger, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            throw new InvalidOperationException("Invalid user ID in token");
        return userId;
    }

    [HttpPost("start")]
    [Authorize(Roles = "FieldAgent")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(FieldSessionResponse))]
    public async Task<IActionResult> StartSession([FromBody] StartFieldSessionRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var command = new StartFieldSessionCommand
            {
                CompanyId = user.CompanyId,
                FieldAgentId = userId,
                Latitude = request.Latitude,
                Longitude = request.Longitude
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
            _logger.LogError(ex, "Error starting field session");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost("{id}/end")]
    [Authorize(Roles = "FieldAgent")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FieldSessionResponse))]
    public async Task<IActionResult> EndSession(Guid id, [FromBody] EndFieldSessionRequest request)
    {
        try
        {
            var userId = GetUserId();
            var command = new EndFieldSessionCommand
            {
                SessionId = id,
                FieldAgentId = userId,
                Latitude = request.Latitude,
                Longitude = request.Longitude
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
            _logger.LogError(ex, "Error ending field session {SessionId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("mine")]
    [Authorize(Roles = "FieldAgent")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FieldSessionResponse))]
    public async Task<IActionResult> GetMySession()
    {
        try
        {
            var userId = GetUserId();
            var result = await _mediator.Send(new GetMyFieldSessionQuery { FieldAgentId = userId });
            if (result == null) return NoContent();
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current field session");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("active")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<FieldSessionResponse>))]
    public async Task<IActionResult> GetActiveSessions()
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new GetActiveFieldSessionsQuery { CompanyId = user.CompanyId });
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting active field sessions");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }
}
