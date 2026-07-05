using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ExpenseManager.Application.Features.Surveys.Handlers;
using ExpenseManager.Application.DTOs.Surveys;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Services;

namespace ExpenseManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SurveysController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<SurveysController> _logger;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISurveyPdfService _surveyPdfService;
    private readonly IEmailService _emailService;

    public SurveysController(
        IMediator mediator,
        ILogger<SurveysController> logger,
        IUnitOfWork unitOfWork,
        ISurveyPdfService surveyPdfService,
        IEmailService emailService)
    {
        _mediator = mediator;
        _logger = logger;
        _unitOfWork = unitOfWork;
        _surveyPdfService = surveyPdfService;
        _emailService = emailService;
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(claim, out var id)) throw new InvalidOperationException("Invalid user ID");
        return id;
    }

    private static bool IsValidEmail(string email)
    {
        try { _ = new System.Net.Mail.MailAddress(email); return true; }
        catch { return false; }
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    public async Task<IActionResult> GetSurveys([FromQuery] bool? isActive = null)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new GetSurveysQuery
            {
                CompanyId = user.CompanyId,
                UserId = userId,
                Role = user.Role,
                IsActive = user.Role == UserRole.FieldAgent ? true : isActive
            });
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting surveys");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    public async Task<IActionResult> GetSurvey(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new GetSurveyQuery
            {
                SurveyId = id,
                CompanyId = user.CompanyId
            });
            if (result == null) return NotFound();
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting survey {Id}", id);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Approver")]
    public async Task<IActionResult> CreateSurvey([FromBody] CreateSurveyRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new CreateSurveyCommand
            {
                CompanyId = user.CompanyId,
                CreatedByUserId = userId,
                Title = request.Title,
                Description = request.Description,
                ValidFrom = request.ValidFrom,
                ValidTo = request.ValidTo,
                Questions = request.Questions,
                AssignedUserIds = request.AssignedUserIds,
                AssignedGroupIds = request.AssignedGroupIds
            });
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating survey");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpPut("{id}/assignments")]
    [Authorize(Roles = "Admin,Approver")]
    public async Task<IActionResult> UpdateAssignments(Guid id, [FromBody] UpdateSurveyAssignmentsRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new UpdateSurveyAssignmentsCommand
            {
                SurveyId = id,
                CompanyId = user.CompanyId,
                AssignedByUserId = userId,
                AssignedUserIds = request.AssignedUserIds,
                AssignedGroupIds = request.AssignedGroupIds
            });
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating survey assignments {Id}", id);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpPost("{id}/responses")]
    [Authorize(Roles = "FieldAgent,Admin,Approver")]
    public async Task<IActionResult> SubmitResponse(Guid id, [FromBody] SubmitSurveyResponseRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var responseId = await _mediator.Send(new SubmitSurveyCommand
            {
                SurveyId = id,
                CompanyId = user.CompanyId,
                FieldAgentId = userId,
                CustomerId = request.CustomerId,
                VisitId = request.VisitId,
                Answers = request.Answers
            });
            return Ok(new { id = responseId });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting survey response");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpGet("{id}/results")]
    [Authorize(Roles = "Admin,Approver")]
    public async Task<IActionResult> GetResults(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var result = await _mediator.Send(new GetSurveyResultsQuery
            {
                SurveyId = id,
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
            _logger.LogError(ex, "Error getting survey results {Id}", id);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpPost("{id}/media")]
    [Authorize(Roles = "FieldAgent,Admin,Approver")]
    [RequestSizeLimit(50 * 1024 * 1024)]
    public async Task<IActionResult> UploadMedia(Guid id, IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "No file provided" });

            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            using var stream = file.OpenReadStream();
            var url = await _mediator.Send(new UploadSurveyMediaCommand
            {
                SurveyId = id,
                CompanyId = user.CompanyId,
                FileStream = stream,
                FileName = file.FileName,
                ContentType = file.ContentType
            });
            return Ok(new { url });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading survey media for survey {Id}", id);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpGet("responses/{responseId}/pdf")]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    public async Task<IActionResult> GetResponsePdf(Guid responseId)
    {
        try
        {
            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var pdfBytes = await _surveyPdfService.GenerateResponsePdfAsync(responseId, user.CompanyId);
            return File(pdfBytes, "application/pdf", $"encuesta-{responseId}.pdf");
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating PDF for response {Id}", responseId);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    [HttpPost("responses/{responseId}/email")]
    [Authorize(Roles = "Admin,Approver,FieldAgent")]
    public async Task<IActionResult> EmailResponsePdf(Guid responseId, [FromBody] EmailSurveyResponseRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.ToEmail) || !IsValidEmail(request.ToEmail))
                return BadRequest(new { error = "Correo inválido" });

            var userId = GetUserId();
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return Unauthorized();

            var response = await _unitOfWork.SurveyResponses.GetByIdAsync(responseId)
                ?? throw new InvalidOperationException("Response not found");
            if (response.CompanyId != user.CompanyId)
                throw new InvalidOperationException("Response not found");

            var pdfBytes = await _surveyPdfService.GenerateResponsePdfAsync(responseId, user.CompanyId);
            var surveyTitle = response.Survey?.Title ?? "Encuesta";

            var sent = await _emailService.SendAsync(
                request.ToEmail,
                request.ToName ?? request.ToEmail,
                $"Resultados de la encuesta: {surveyTitle}",
                EmailTemplates.SurveyResponseEmailTemplate(surveyTitle),
                new[] { new EmailAttachment($"encuesta-{responseId}.pdf", pdfBytes, "application/pdf") });

            if (!sent) return StatusCode(502, new { error = "No se pudo enviar el correo" });
            return Ok(new { sent = true });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error emailing PDF for response {Id}", responseId);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }
}
