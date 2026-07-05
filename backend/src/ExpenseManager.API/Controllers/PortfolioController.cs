using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Features.Portfolio.Commands;
using ExpenseManager.Application.Features.Portfolio.Queries;
using ExpenseManager.Application.DTOs.Portfolio;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PortfolioController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<PortfolioController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public PortfolioController(IMediator mediator, ILogger<PortfolioController> logger, IUnitOfWork unitOfWork)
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

    [HttpGet("invoices")]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    public async Task<IActionResult> GetInvoices(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        [FromQuery] Guid? customerId = null,
        [FromQuery] InvoiceStatus? status = null)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new GetInvoicesQuery
            {
                CompanyId = user.CompanyId,
                PageNumber = pageNumber,
                PageSize = pageSize,
                CustomerId = customerId,
                Status = status
            });
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting invoices");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpGet("payments")]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    public async Task<IActionResult> GetPayments(
        [FromQuery] Guid? agentId = null,
        [FromQuery] Guid? customerId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var effectiveAgentId = user.Role == UserRole.FieldAgent ? userId : agentId;

            var result = await _mediator.Send(new GetPaymentsQuery
            {
                CompanyId = user.CompanyId,
                AgentId = effectiveAgentId,
                CustomerId = customerId,
                From = from,
                To = to
            });
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting payments");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpPost("payments")]
    [Authorize(Roles = "FieldAgent,Admin,Approver")]
    public async Task<IActionResult> RegisterPayment([FromBody] RegisterPaymentRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            if (!Enum.TryParse<PaymentMethod>(request.Method, out var method))
                return BadRequest(new { error = "Invalid payment method. Use: Cash, Check, Transfer" });

            var result = await _mediator.Send(new RegisterPaymentCommand
            {
                CompanyId = user.CompanyId,
                FieldAgentId = userId,
                InvoiceId = request.InvoiceId,
                VisitId = request.VisitId,
                Amount = request.Amount,
                Method = method,
                Reference = request.Reference,
                Notes = request.Notes
            });
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering payment");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }
}
