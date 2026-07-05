using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize]
public class AiController : ControllerBase
{
    private readonly IAnomalyDetectionService _anomalyService;
    private readonly IRouteOptimizationService _routeService;
    private readonly ILogger<AiController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public AiController(
        IAnomalyDetectionService anomalyService,
        IRouteOptimizationService routeService,
        ILogger<AiController> logger,
        IUnitOfWork unitOfWork)
    {
        _anomalyService = anomalyService;
        _routeService = routeService;
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(claim, out var id)) throw new InvalidOperationException("Invalid user ID");
        return id;
    }

    [HttpGet("expense-anomalies")]
    [Authorize(Roles = "Admin,Approver")]
    public async Task<IActionResult> GetExpenseAnomalies(
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var effectiveFrom = from ?? DateTime.UtcNow.AddDays(-30);
            var effectiveTo = to ?? DateTime.UtcNow;

            var anomalies = await _anomalyService.DetectExpenseAnomaliesAsync(
                user.CompanyId, effectiveFrom, effectiveTo);
            return Ok(anomalies);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error detecting anomalies");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpGet("portfolio-risk")]
    [Authorize(Roles = "Admin,Approver")]
    public async Task<IActionResult> GetPortfolioRisk()
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var risk = await _anomalyService.AssessPortfolioRiskAsync(user.CompanyId);
            return Ok(risk);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assessing portfolio risk");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpGet("route-suggestion")]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    public async Task<IActionResult> GetRouteSuggestion(
        [FromQuery] Guid? agentId = null,
        [FromQuery] DateTime? date = null)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var effectiveAgentId = user.Role == UserRole.FieldAgent ? userId : (agentId ?? userId);
            var effectiveDate = date ?? DateTime.UtcNow.Date;

            var route = await _routeService.OptimizeRouteAsync(
                effectiveAgentId, user.CompanyId, effectiveDate);
            return Ok(route);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error optimizing route");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }
}
