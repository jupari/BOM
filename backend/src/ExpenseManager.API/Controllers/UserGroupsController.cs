using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Features.UserGroups.Handlers;
using ExpenseManager.Application.DTOs.UserGroups;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserGroupsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<UserGroupsController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public UserGroupsController(IMediator mediator, ILogger<UserGroupsController> logger, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(claim, out var id)) throw new InvalidOperationException("Invalid user ID");
        return id;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Approver")]
    public async Task<IActionResult> GetGroups()
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new GetUserGroupsQuery { CompanyId = user.CompanyId });
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user groups");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Approver")]
    public async Task<IActionResult> GetGroup(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new GetUserGroupQuery { GroupId = id, CompanyId = user.CompanyId });
            if (result == null) return NotFound();
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user group {Id}", id);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Approver")]
    public async Task<IActionResult> CreateGroup([FromBody] CreateUserGroupRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new CreateUserGroupCommand
            {
                CompanyId = user.CompanyId,
                CreatedByUserId = userId,
                Name = request.Name,
                Description = request.Description,
                UserIds = request.UserIds
            });
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user group");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Approver")]
    public async Task<IActionResult> UpdateGroup(Guid id, [FromBody] UpdateUserGroupRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new UpdateUserGroupCommand
            {
                GroupId = id,
                CompanyId = user.CompanyId,
                Name = request.Name,
                Description = request.Description,
                UserIds = request.UserIds
            });
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user group {Id}", id);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Approver")]
    public async Task<IActionResult> DeleteGroup(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            await _mediator.Send(new DeleteUserGroupCommand { GroupId = id, CompanyId = user.CompanyId });
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user group {Id}", id);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }
}
