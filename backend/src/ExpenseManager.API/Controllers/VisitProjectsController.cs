using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Features.VisitProjects.Commands;
using ExpenseManager.Application.Features.VisitProjects.Queries;
using ExpenseManager.Application.DTOs.VisitProjects;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VisitProjectsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<VisitProjectsController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public VisitProjectsController(IMediator mediator, ILogger<VisitProjectsController> logger, IUnitOfWork unitOfWork)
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

    [HttpGet]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VisitProjectListResponse))]
    public async Task<IActionResult> GetProjects(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] VisitProjectStatus? status = null)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var query = new GetVisitProjectsQuery
            {
                CompanyId = user.CompanyId,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Status = status
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting visit projects");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("{id}/summary")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VisitProjectSummaryResponse))]
    public async Task<IActionResult> GetProjectSummary(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var query = new GetVisitProjectSummaryQuery { ProjectId = id, CompanyId = user.CompanyId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting visit project summary {ProjectId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(VisitProjectResponse))]
    public async Task<IActionResult> CreateProject([FromBody] CreateVisitProjectRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var command = new CreateVisitProjectCommand
            {
                CompanyId = user.CompanyId,
                CreatedByUserId = userId,
                Name = request.Name,
                Description = request.Description,
                StartDate = request.StartDate,
                EndDate = request.EndDate
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetProjects), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating visit project");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VisitProjectResponse))]
    public async Task<IActionResult> UpdateProject(Guid id, [FromBody] UpdateVisitProjectRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var command = new UpdateVisitProjectCommand
            {
                Id = id,
                CompanyId = user.CompanyId,
                Name = request.Name,
                Description = request.Description,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Status = request.Status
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
            _logger.LogError(ex, "Error updating visit project {ProjectId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            await _mediator.Send(new DeleteVisitProjectCommand { Id = id, CompanyId = user.CompanyId });
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting visit project {ProjectId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }
}
