using MediatR;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Surveys.Handlers;

public class UploadSurveyMediaCommand : IRequest<string>
{
    public Guid SurveyId { get; set; }
    public Guid CompanyId { get; set; }
    public Stream FileStream { get; set; } = Stream.Null;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
}

public class UploadSurveyMediaHandler : IRequestHandler<UploadSurveyMediaCommand, string>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStorageService _storageService;
    private readonly IReceiptUrlResolver _urlResolver;

    public UploadSurveyMediaHandler(IUnitOfWork unitOfWork, IStorageService storageService, IReceiptUrlResolver urlResolver)
    {
        _unitOfWork = unitOfWork;
        _storageService = storageService;
        _urlResolver = urlResolver;
    }

    public async Task<string> Handle(UploadSurveyMediaCommand request, CancellationToken cancellationToken)
    {
        var survey = await _unitOfWork.Surveys.GetByIdAsync(request.SurveyId, cancellationToken)
            ?? throw new InvalidOperationException("Survey not found");
        if (survey.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Survey not found");

        using var ms = new MemoryStream();
        await request.FileStream.CopyToAsync(ms, cancellationToken);
        var fileBytes = ms.ToArray();

        var storageName = $"surveys/{request.CompanyId}/{request.SurveyId}/{Guid.NewGuid()}_{request.FileName}";
        var fileUrl = await _storageService.UploadAsync(storageName, fileBytes, request.ContentType, cancellationToken);
        return _urlResolver.Resolve(fileUrl) ?? fileUrl;
    }
}
