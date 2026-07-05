namespace ExpenseManager.Domain.Entities;

public enum QuestionType
{
    Text = 0,
    SingleChoice = 1,
    MultipleChoice = 2,
    Scale = 3,
    YesNo = 4,
    PhotoCapture = 5,
    VideoCapture = 6,
    Email = 7,
    Signature = 8
}

public class Survey
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<SurveyQuestion> Questions { get; set; } = new List<SurveyQuestion>();
    public ICollection<SurveyResponse> Responses { get; set; } = new List<SurveyResponse>();
    public ICollection<SurveyAssignment> Assignments { get; set; } = new List<SurveyAssignment>();
}

public class SurveyQuestion
{
    public Guid Id { get; set; }
    public Guid SurveyId { get; set; }
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int Order { get; set; }
    public bool IsRequired { get; set; } = true;
    public string? OptionsJson { get; set; }
    public int? ScaleMin { get; set; }
    public int? ScaleMax { get; set; }

    public Survey? Survey { get; set; }
    public ICollection<SurveyAnswer> Answers { get; set; } = new List<SurveyAnswer>();
}

public class SurveyResponse
{
    public Guid Id { get; set; }
    public Guid SurveyId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid FieldAgentId { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? VisitId { get; set; }
    public DateTime RespondedAt { get; set; } = DateTime.UtcNow;

    public Survey? Survey { get; set; }
    public User? FieldAgent { get; set; }
    public Customer? Customer { get; set; }
    public Visit? Visit { get; set; }
    public ICollection<SurveyAnswer> Answers { get; set; } = new List<SurveyAnswer>();
}

public class SurveyAnswer
{
    public Guid Id { get; set; }
    public Guid ResponseId { get; set; }
    public Guid QuestionId { get; set; }
    public string? Value { get; set; }

    public SurveyResponse? Response { get; set; }
    public SurveyQuestion? Question { get; set; }
}
