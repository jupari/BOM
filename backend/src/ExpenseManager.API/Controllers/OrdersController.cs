using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Features.Orders.Commands;
using ExpenseManager.Application.Features.Orders.Queries;
using ExpenseManager.Application.DTOs.Orders;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrdersController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public OrdersController(IMediator mediator, ILogger<OrdersController> logger, IUnitOfWork unitOfWork)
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
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    public async Task<IActionResult> GetOrders(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        [FromQuery] Guid? customerId = null, [FromQuery] Guid? visitId = null,
        [FromQuery] OrderStatus? status = null,
        [FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var agentId = user.Role == UserRole.FieldAgent ? userId : (Guid?)null;

            var result = await _mediator.Send(new GetOrdersQuery
            {
                CompanyId = user.CompanyId,
                PageNumber = pageNumber, PageSize = pageSize,
                AgentId = agentId, CustomerId = customerId,
                VisitId = visitId, Status = status,
                FromDate = fromDate, ToDate = toDate
            });
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orders");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    public async Task<IActionResult> GetOrderById(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new GetOrderByIdQuery
            {
                OrderId = id,
                CompanyId = user.CompanyId,
                RequestingUserId = userId,
                RestrictToOwnOrders = user.Role == UserRole.FieldAgent
            });
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting order {OrderId}", id);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpPost]
    [Authorize(Roles = "FieldAgent,Admin,Approver")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new CreateOrderCommand
            {
                CompanyId = user.CompanyId,
                FieldAgentId = userId,
                CustomerId = request.CustomerId,
                VisitId = request.VisitId,
                Notes = request.Notes,
                Items = request.Items.Select(i => new CreateOrderItemCommand
                {
                    ProductId = i.ProductId,
                    ProductVariantId = i.ProductVariantId,
                    Quantity = i.Quantity
                }).ToList()
            });
            return CreatedAtAction(nameof(GetOrders), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    public async Task<IActionResult> UpdateOrder(Guid id, [FromBody] UpdateOrderRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new UpdateOrderCommand
            {
                OrderId = id,
                CompanyId = user.CompanyId,
                RequestingUserId = userId,
                RestrictToOwnOrders = user.Role == UserRole.FieldAgent,
                CustomerId = request.CustomerId,
                VisitId = request.VisitId,
                Notes = request.Notes,
                Items = request.Items.Select(i => new CreateOrderItemCommand
                {
                    ProductId = i.ProductId,
                    ProductVariantId = i.ProductVariantId,
                    Quantity = i.Quantity
                }).ToList()
            });
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order {OrderId}", id);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            if (!Enum.TryParse<OrderStatus>(request.Status, out var status))
                return BadRequest(new { error = "Invalid status" });

            var result = await _mediator.Send(new UpdateOrderStatusCommand
            {
                OrderId = id,
                CompanyId = user.CompanyId,
                RequestingUserId = userId,
                RestrictToOwnOrders = user.Role == UserRole.FieldAgent,
                NewStatus = status
            });
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order status");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }
}
