using MediatR;
using ExpenseManager.Application.Features.Admin.Queries;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, AuditLogListResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAuditLogsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AuditLogListResponse> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var logs = await _unitOfWork.AuditLogs.GetByCompanyAsync(
            request.CompanyId, request.PageNumber, request.PageSize, request.Action, request.From, request.To,
            request.EntityType, request.EntityId, request.UserEmail, request.DetailsSearch, cancellationToken);

        var totalCount = await _unitOfWork.AuditLogs.CountByCompanyAsync(
            request.CompanyId, request.Action, request.From, request.To,
            request.EntityType, request.EntityId, request.UserEmail, request.DetailsSearch, cancellationToken);

        var items = logs.Select(l => new AuditLogResponse
        {
            Id = l.Id,
            UserId = l.UserId,
            UserEmail = l.UserEmail,
            Action = l.Action,
            EntityType = l.EntityType,
            EntityId = l.EntityId,
            Details = l.Details,
            IpAddress = l.IpAddress,
            CreatedAt = l.CreatedAt
        }).ToList();

        return new AuditLogListResponse
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
