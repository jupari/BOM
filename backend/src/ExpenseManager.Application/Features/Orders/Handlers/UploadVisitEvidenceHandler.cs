using MediatR;
using ExpenseManager.Application.DTOs.Orders;
using ExpenseManager.Application.Features.Orders.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Orders.Handlers;

public class UploadVisitEvidenceHandler : IRequestHandler<UploadVisitEvidenceCommand, VisitEvidenceResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStorageService _storageService;
    private readonly IReceiptUrlResolver _urlResolver;

    public UploadVisitEvidenceHandler(IUnitOfWork unitOfWork, IStorageService storageService, IReceiptUrlResolver urlResolver)
    {
        _unitOfWork = unitOfWork;
        _storageService = storageService;
        _urlResolver = urlResolver;
    }

    public async Task<VisitEvidenceResponse> Handle(UploadVisitEvidenceCommand request, CancellationToken cancellationToken)
    {
        var visit = await _unitOfWork.Visits.GetByIdAsync(request.VisitId, cancellationToken)
            ?? throw new InvalidOperationException("Visit not found");

        if (visit.FieldAgentId != request.FieldAgentId)
            throw new InvalidOperationException("Visit not found");

        using var ms = new MemoryStream();
        await request.FileStream.CopyToAsync(ms, cancellationToken);
        var fileBytes = ms.ToArray();

        var storageName = $"evidence/{visit.CompanyId}/{visit.Id}/{request.FileName}";
        var fileUrl = await _storageService.UploadAsync(storageName, fileBytes, request.ContentType, cancellationToken);

        var evidence = new VisitEvidence
        {
            Id = Guid.NewGuid(),
            VisitId = request.VisitId,
            FieldAgentId = request.FieldAgentId,
            Type = request.Type,
            FileUrl = fileUrl,
            Description = request.Description,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            CapturedAt = DateTime.UtcNow
        };

        _unitOfWork.VisitEvidences.Add(evidence);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(evidence, string.Empty, _urlResolver);
    }

    internal static VisitEvidenceResponse MapToResponse(VisitEvidence e, string agentName, IReceiptUrlResolver? urlResolver = null) => new()
    {
        Id = e.Id,
        VisitId = e.VisitId,
        FieldAgentId = e.FieldAgentId,
        FieldAgentName = agentName,
        Type = e.Type.ToString(),
        FileUrl = urlResolver?.Resolve(e.FileUrl) ?? e.FileUrl,
        Description = e.Description,
        Latitude = e.Latitude,
        Longitude = e.Longitude,
        CapturedAt = e.CapturedAt
    };
}
