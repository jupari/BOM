using System.Text.Json;
using MediatR;
using ExpenseManager.Application.DTOs.Surveys;
using ExpenseManager.Application.Interfaces;
using DomainEntities = ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Surveys.Handlers;

// --- Commands ---

public class CreateSurveyCommand : IRequest<SurveyDto>
{
    public Guid CompanyId { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public List<CreateSurveyQuestionRequest> Questions { get; set; } = new();
    public List<Guid> AssignedUserIds { get; set; } = new();
    public List<Guid> AssignedGroupIds { get; set; } = new();
}

public class UpdateSurveyAssignmentsCommand : IRequest<SurveyDto>
{
    public Guid SurveyId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid AssignedByUserId { get; set; }
    public List<Guid> AssignedUserIds { get; set; } = new();
    public List<Guid> AssignedGroupIds { get; set; } = new();
}

public class SubmitSurveyCommand : IRequest<Guid>
{
    public Guid SurveyId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid FieldAgentId { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? VisitId { get; set; }
    public List<SubmitAnswerRequest> Answers { get; set; } = new();
}

// --- Queries ---

public class GetSurveysQuery : IRequest<SurveyListResponse>
{
    public Guid CompanyId { get; set; }
    public Guid UserId { get; set; }
    public DomainEntities.UserRole Role { get; set; }
    public bool? IsActive { get; set; }
}

public class GetSurveyQuery : IRequest<SurveyDto?>
{
    public Guid SurveyId { get; set; }
    public Guid CompanyId { get; set; }
}

public class GetSurveyResultsQuery : IRequest<SurveyResultsResponse>
{
    public Guid SurveyId { get; set; }
    public Guid CompanyId { get; set; }
}

// --- Mapper ---

internal static class SurveyMapper
{
    internal static SurveyDto ToDto(DomainEntities.Survey s) => new()
    {
        Id = s.Id,
        CompanyId = s.CompanyId,
        Title = s.Title,
        Description = s.Description,
        IsActive = s.IsActive,
        ValidFrom = s.ValidFrom,
        ValidTo = s.ValidTo,
        CreatedAt = s.CreatedAt,
        ResponseCount = s.Responses.Count,
        Questions = s.Questions.OrderBy(q => q.Order).Select(q => new SurveyQuestionDto
        {
            Id = q.Id,
            Text = q.Text,
            Type = q.Type.ToString(),
            Order = q.Order,
            IsRequired = q.IsRequired,
            Options = q.OptionsJson != null
                ? JsonSerializer.Deserialize<List<string>>(q.OptionsJson)
                : null,
            ScaleMin = q.ScaleMin,
            ScaleMax = q.ScaleMax
        }).ToList(),
        AssignedUserIds = s.Assignments.Where(a => a.UserId.HasValue).Select(a => a.UserId!.Value).ToList(),
        AssignedGroupIds = s.Assignments.Where(a => a.UserGroupId.HasValue).Select(a => a.UserGroupId!.Value).ToList()
    };
}

// --- Handlers ---

public class CreateSurveyHandler : IRequestHandler<CreateSurveyCommand, SurveyDto>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateSurveyHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<SurveyDto> Handle(CreateSurveyCommand request, CancellationToken cancellationToken)
    {
        var assignments = new List<DomainEntities.SurveyAssignment>();
        assignments.AddRange(request.AssignedUserIds.Distinct().Select(uid => new DomainEntities.SurveyAssignment
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            UserId = uid,
            AssignedByUserId = request.CreatedByUserId,
            AssignedAt = DateTime.UtcNow
        }));
        assignments.AddRange(request.AssignedGroupIds.Distinct().Select(gid => new DomainEntities.SurveyAssignment
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            UserGroupId = gid,
            AssignedByUserId = request.CreatedByUserId,
            AssignedAt = DateTime.UtcNow
        }));

        var survey = new DomainEntities.Survey
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            Title = request.Title,
            Description = request.Description,
            ValidFrom = request.ValidFrom.HasValue
                ? DateTime.SpecifyKind(request.ValidFrom.Value, DateTimeKind.Utc)
                : null,
            ValidTo = request.ValidTo.HasValue
                ? DateTime.SpecifyKind(request.ValidTo.Value, DateTimeKind.Utc)
                : null,
            Questions = request.Questions.Select((q, i) => new DomainEntities.SurveyQuestion
            {
                Id = Guid.NewGuid(),
                Text = q.Text,
                Type = Enum.Parse<DomainEntities.QuestionType>(q.Type),
                Order = q.Order > 0 ? q.Order : i + 1,
                IsRequired = q.IsRequired,
                OptionsJson = q.Options != null ? JsonSerializer.Serialize(q.Options) : null,
                ScaleMin = q.ScaleMin,
                ScaleMax = q.ScaleMax
            }).ToList(),
            Assignments = assignments
        };
        _unitOfWork.Surveys.Add(survey);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return SurveyMapper.ToDto(survey);
    }
}

public class UpdateSurveyAssignmentsHandler : IRequestHandler<UpdateSurveyAssignmentsCommand, SurveyDto>
{
    private readonly IUnitOfWork _unitOfWork;
    public UpdateSurveyAssignmentsHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<SurveyDto> Handle(UpdateSurveyAssignmentsCommand request, CancellationToken cancellationToken)
    {
        var survey = await _unitOfWork.Surveys.GetByIdAsync(request.SurveyId, cancellationToken)
            ?? throw new InvalidOperationException("Survey not found");
        if (survey.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Survey not found");

        survey.Assignments.Clear();
        foreach (var uid in request.AssignedUserIds.Distinct())
        {
            survey.Assignments.Add(new DomainEntities.SurveyAssignment
            {
                Id = Guid.NewGuid(),
                SurveyId = survey.Id,
                CompanyId = survey.CompanyId,
                UserId = uid,
                AssignedByUserId = request.AssignedByUserId,
                AssignedAt = DateTime.UtcNow
            });
        }
        foreach (var gid in request.AssignedGroupIds.Distinct())
        {
            survey.Assignments.Add(new DomainEntities.SurveyAssignment
            {
                Id = Guid.NewGuid(),
                SurveyId = survey.Id,
                CompanyId = survey.CompanyId,
                UserGroupId = gid,
                AssignedByUserId = request.AssignedByUserId,
                AssignedAt = DateTime.UtcNow
            });
        }

        _unitOfWork.Surveys.Update(survey);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return SurveyMapper.ToDto(survey);
    }
}

public class GetSurveysHandler : IRequestHandler<GetSurveysQuery, SurveyListResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetSurveysHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<SurveyListResponse> Handle(GetSurveysQuery request, CancellationToken cancellationToken)
    {
        var forUserId = request.Role == DomainEntities.UserRole.FieldAgent ? request.UserId : (Guid?)null;
        var (items, totalCount) = await _unitOfWork.Surveys.GetByCompanyIdAsync(
            request.CompanyId, request.IsActive, forUserId, cancellationToken);
        return new SurveyListResponse
        {
            Items = items.Select(SurveyMapper.ToDto).ToList(),
            TotalCount = totalCount
        };
    }
}

public class GetSurveyHandler : IRequestHandler<GetSurveyQuery, SurveyDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetSurveyHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<SurveyDto?> Handle(GetSurveyQuery request, CancellationToken cancellationToken)
    {
        var survey = await _unitOfWork.Surveys.GetByIdAsync(request.SurveyId, cancellationToken);
        if (survey == null || survey.CompanyId != request.CompanyId) return null;
        return SurveyMapper.ToDto(survey);
    }
}

public class SubmitSurveyHandler : IRequestHandler<SubmitSurveyCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    public SubmitSurveyHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Guid> Handle(SubmitSurveyCommand request, CancellationToken cancellationToken)
    {
        var survey = await _unitOfWork.Surveys.GetByIdAsync(request.SurveyId, cancellationToken)
            ?? throw new InvalidOperationException("Survey not found");

        if (survey.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Survey not found");

        var surveyResponse = new DomainEntities.SurveyResponse
        {
            Id = Guid.NewGuid(),
            SurveyId = request.SurveyId,
            CompanyId = request.CompanyId,
            FieldAgentId = request.FieldAgentId,
            CustomerId = request.CustomerId,
            VisitId = request.VisitId,
            RespondedAt = DateTime.UtcNow,
            Answers = request.Answers.Select(a => new DomainEntities.SurveyAnswer
            {
                Id = Guid.NewGuid(),
                QuestionId = a.QuestionId,
                Value = a.Value
            }).ToList()
        };

        _unitOfWork.SurveyResponses.Add(surveyResponse);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return surveyResponse.Id;
    }
}

public class GetSurveyResultsHandler : IRequestHandler<GetSurveyResultsQuery, SurveyResultsResponse>
{
    private static readonly HashSet<DomainEntities.QuestionType> NonAggregableTypes = new()
    {
        DomainEntities.QuestionType.PhotoCapture,
        DomainEntities.QuestionType.VideoCapture,
        DomainEntities.QuestionType.Signature
    };

    private readonly IUnitOfWork _unitOfWork;
    public GetSurveyResultsHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<SurveyResultsResponse> Handle(GetSurveyResultsQuery request, CancellationToken cancellationToken)
    {
        var survey = await _unitOfWork.Surveys.GetByIdAsync(request.SurveyId, cancellationToken)
            ?? throw new InvalidOperationException("Survey not found");

        if (survey.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Survey not found");

        var responses = await _unitOfWork.SurveyResponses.GetBySurveyIdAsync(request.SurveyId, cancellationToken);
        var totalResponses = responses.Count;

        var questionResults = survey.Questions.OrderBy(q => q.Order).Select(q =>
        {
            if (NonAggregableTypes.Contains(q.Type))
            {
                return new QuestionResultDto
                {
                    QuestionId = q.Id,
                    Text = q.Text,
                    Type = q.Type.ToString(),
                    Aggregates = new List<AnswerAggregateDto>()
                };
            }

            var allAnswers = responses
                .SelectMany(r => r.Answers.Where(a => a.QuestionId == q.Id && a.Value != null))
                .Select(a => a.Value!)
                .ToList();

            var aggregates = allAnswers
                .GroupBy(v => v)
                .Select(g => new AnswerAggregateDto
                {
                    Value = g.Key,
                    Count = g.Count(),
                    Percentage = totalResponses > 0 ? Math.Round(g.Count() * 100.0 / totalResponses, 1) : 0
                })
                .OrderByDescending(a => a.Count)
                .ToList();

            return new QuestionResultDto
            {
                QuestionId = q.Id,
                Text = q.Text,
                Type = q.Type.ToString(),
                Aggregates = aggregates
            };
        }).ToList();

        return new SurveyResultsResponse
        {
            SurveyId = survey.Id,
            Title = survey.Title,
            TotalResponses = totalResponses,
            QuestionResults = questionResults
        };
    }
}
