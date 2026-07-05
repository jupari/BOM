namespace ExpenseManager.Application.DTOs.Surveys;

public class SurveyQuestionDto
{
    public Guid Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsRequired { get; set; }
    public List<string>? Options { get; set; }
    public int? ScaleMin { get; set; }
    public int? ScaleMax { get; set; }
}

public class SurveyDto
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<SurveyQuestionDto> Questions { get; set; } = new();
    public int ResponseCount { get; set; }
    public List<Guid> AssignedUserIds { get; set; } = new();
    public List<Guid> AssignedGroupIds { get; set; } = new();
}

public class SurveyListResponse
{
    public List<SurveyDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
}

public class CreateSurveyRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public List<CreateSurveyQuestionRequest> Questions { get; set; } = new();
    public List<Guid> AssignedUserIds { get; set; } = new();
    public List<Guid> AssignedGroupIds { get; set; } = new();
}

public class UpdateSurveyAssignmentsRequest
{
    public List<Guid> AssignedUserIds { get; set; } = new();
    public List<Guid> AssignedGroupIds { get; set; } = new();
}

public class EmailSurveyResponseRequest
{
    public string ToEmail { get; set; } = string.Empty;
    public string? ToName { get; set; }
}

public class CreateSurveyQuestionRequest
{
    public string Text { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsRequired { get; set; } = true;
    public List<string>? Options { get; set; }
    public int? ScaleMin { get; set; }
    public int? ScaleMax { get; set; }
}

public class SubmitSurveyResponseRequest
{
    public Guid? CustomerId { get; set; }
    public Guid? VisitId { get; set; }
    public List<SubmitAnswerRequest> Answers { get; set; } = new();
}

public class SubmitAnswerRequest
{
    public Guid QuestionId { get; set; }
    public string? Value { get; set; }
}

public class SurveyResultsResponse
{
    public Guid SurveyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int TotalResponses { get; set; }
    public List<QuestionResultDto> QuestionResults { get; set; } = new();
}

public class QuestionResultDto
{
    public Guid QuestionId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public List<AnswerAggregateDto> Aggregates { get; set; } = new();
}

public class AnswerAggregateDto
{
    public string Value { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Percentage { get; set; }
}
