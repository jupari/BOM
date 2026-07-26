using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Features.Customers.Commands;
using ExpenseManager.Application.Features.Customers.Queries;
using ExpenseManager.Application.DTOs.Customers;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CustomersController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public CustomersController(IMediator mediator, ILogger<CustomersController> logger, IUnitOfWork unitOfWork)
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
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerListResponse))]
    public async Task<IActionResult> GetCustomers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? zone = null,
        [FromQuery] string? name = null,
        [FromQuery] string? documentNumber = null,
        [FromQuery] string? phone = null,
        [FromQuery] string? agentName = null,
        [FromQuery] string? type = null)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var query = new GetCustomersQuery
            {
                CompanyId = user.CompanyId,
                PageNumber = pageNumber,
                PageSize = pageSize,
                IsActive = isActive,
                Zone = zone,
                Name = name,
                DocumentNumber = documentNumber,
                Phone = phone,
                AgentName = agentName,
                Type = type
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting customers");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCustomerById(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var query = new GetCustomerByIdQuery { CustomerId = id, CompanyId = user.CompanyId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting customer {CustomerId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(CustomerResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var command = new CreateCustomerCommand
            {
                CompanyId = user.CompanyId,
                Name = request.Name,
                DocumentNumber = request.DocumentNumber,
                Address = request.Address,
                Phone = request.Phone,
                ContactEmail = request.ContactEmail,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Zone = request.Zone,
                Type = request.Type,
                AssignedAgentId = request.AssignedAgentId
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetCustomerById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating customer");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Approver")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCustomer(Guid id, [FromBody] UpdateCustomerRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            string? agentName = null;
            if (request.AssignedAgentId != Guid.Empty)
            {
                var agent = await _unitOfWork.Users.GetByIdAsync((Guid)request.AssignedAgentId, CancellationToken.None);
                agentName = agent?.Name;
            }
            if (user == null) return Unauthorized();

            var command = new UpdateCustomerCommand
            {
                CustomerId = id,
                CompanyId = user.CompanyId,
                Name = request.Name,
                DocumentNumber = request.DocumentNumber,
                Address = request.Address,
                Phone = request.Phone,
                ContactEmail = request.ContactEmail,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Zone = request.Zone,
                Type = request.Type,
                AssignedAgentId = request.AssignedAgentId,
                AssignedAgentName = agentName,
                IsActive = request.IsActive
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating customer {CustomerId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCustomer(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId, CancellationToken.None);
            if (user == null) return Unauthorized();

            var command = new DeleteCustomerCommand { CustomerId = id, CompanyId = user.CompanyId };
            await _mediator.Send(command);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting customer {CustomerId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred" });
        }
    }
}
