using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Features.Orders.Commands;
using ExpenseManager.Application.Features.Orders.Queries;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/visits/{visitId}/evidence")]
[Authorize]
public class VisitEvidenceController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<VisitEvidenceController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public VisitEvidenceController(IMediator mediator, ILogger<VisitEvidenceController> logger, IUnitOfWork unitOfWork)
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
    public async Task<IActionResult> GetEvidence(Guid visitId)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new GetVisitEvidenceQuery
            {
                VisitId = visitId,
                CompanyId = user.CompanyId
            });
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting evidence for visit {VisitId}", visitId);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpPost]
    [Authorize(Roles = "FieldAgent")]
    [RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<IActionResult> UploadEvidence(Guid visitId, IFormFile file,
        [FromForm] string? description = null,
        [FromForm] decimal? latitude = null,
        [FromForm] decimal? longitude = null,
        [FromForm] EvidenceType type = EvidenceType.Photo)
    {
        try
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "No file provided" });

            var userId = GetUserId();

            using var stream = file.OpenReadStream();
            var result = await _mediator.Send(new UploadVisitEvidenceCommand
            {
                VisitId = visitId,
                FieldAgentId = userId,
                Type = type,
                FileStream = stream,
                FileName = file.FileName,
                ContentType = file.ContentType,
                Description = description,
                Latitude = latitude,
                Longitude = longitude
            });
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading evidence for visit {VisitId}", visitId);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }
}
