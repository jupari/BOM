using MediatR;
using ExpenseManager.Application.DTOs.UserGroups;
using ExpenseManager.Application.Interfaces;
using DomainEntities = ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.UserGroups.Handlers;

// --- Commands ---

public class CreateUserGroupCommand : IRequest<UserGroupDto>
{
    public Guid CompanyId { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<Guid> UserIds { get; set; } = new();
}

public class UpdateUserGroupCommand : IRequest<UserGroupDto>
{
    public Guid GroupId { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<Guid> UserIds { get; set; } = new();
}

public class DeleteUserGroupCommand : IRequest<Unit>
{
    public Guid GroupId { get; set; }
    public Guid CompanyId { get; set; }
}

// --- Queries ---

public class GetUserGroupsQuery : IRequest<UserGroupListResponse>
{
    public Guid CompanyId { get; set; }
}

public class GetUserGroupQuery : IRequest<UserGroupDto?>
{
    public Guid GroupId { get; set; }
    public Guid CompanyId { get; set; }
}

// --- Mapper ---

internal static class UserGroupMapper
{
    internal static UserGroupDto ToDto(DomainEntities.UserGroup g) => new()
    {
        Id = g.Id,
        CompanyId = g.CompanyId,
        Name = g.Name,
        Description = g.Description,
        CreatedAt = g.CreatedAt,
        Members = g.Members.Select(m => new UserGroupMemberDto
        {
            UserId = m.UserId,
            UserName = m.User?.Name ?? string.Empty,
            UserEmail = m.User?.Email ?? string.Empty
        }).ToList()
    };
}

// --- Handlers ---

public class CreateUserGroupHandler : IRequestHandler<CreateUserGroupCommand, UserGroupDto>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateUserGroupHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<UserGroupDto> Handle(CreateUserGroupCommand request, CancellationToken cancellationToken)
    {
        var group = new DomainEntities.UserGroup
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            Name = request.Name,
            Description = request.Description,
            CreatedByUserId = request.CreatedByUserId,
            Members = request.UserIds.Distinct().Select(uid => new DomainEntities.UserGroupMember
            {
                Id = Guid.NewGuid(),
                UserId = uid
            }).ToList()
        };
        _unitOfWork.UserGroups.Add(group);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _unitOfWork.UserGroups.GetByIdAsync(group.Id, cancellationToken);
        return UserGroupMapper.ToDto(saved!);
    }
}

public class UpdateUserGroupHandler : IRequestHandler<UpdateUserGroupCommand, UserGroupDto>
{
    private readonly IUnitOfWork _unitOfWork;
    public UpdateUserGroupHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<UserGroupDto> Handle(UpdateUserGroupCommand request, CancellationToken cancellationToken)
    {
        var group = await _unitOfWork.UserGroups.GetByIdAsync(request.GroupId, cancellationToken)
            ?? throw new InvalidOperationException("Group not found");
        if (group.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Group not found");

        group.Name = request.Name;
        group.Description = request.Description;

        var requestedIds = request.UserIds.Distinct().ToHashSet();
        foreach (var member in group.Members.Where(m => !requestedIds.Contains(m.UserId)).ToList())
            group.Members.Remove(member);

        var existingIds = group.Members.Select(m => m.UserId).ToHashSet();
        foreach (var uid in requestedIds.Where(uid => !existingIds.Contains(uid)))
            group.Members.Add(new DomainEntities.UserGroupMember { Id = Guid.NewGuid(), UserGroupId = group.Id, UserId = uid });

        _unitOfWork.UserGroups.Update(group);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _unitOfWork.UserGroups.GetByIdAsync(group.Id, cancellationToken);
        return UserGroupMapper.ToDto(saved!);
    }
}

public class DeleteUserGroupHandler : IRequestHandler<DeleteUserGroupCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteUserGroupHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(DeleteUserGroupCommand request, CancellationToken cancellationToken)
    {
        var group = await _unitOfWork.UserGroups.GetByIdAsync(request.GroupId, cancellationToken)
            ?? throw new InvalidOperationException("Group not found");
        if (group.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Group not found");

        _unitOfWork.UserGroups.Remove(group);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public class GetUserGroupsHandler : IRequestHandler<GetUserGroupsQuery, UserGroupListResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetUserGroupsHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<UserGroupListResponse> Handle(GetUserGroupsQuery request, CancellationToken cancellationToken)
    {
        var groups = await _unitOfWork.UserGroups.GetByCompanyIdAsync(request.CompanyId, cancellationToken);
        return new UserGroupListResponse { Items = groups.Select(UserGroupMapper.ToDto).ToList() };
    }
}

public class GetUserGroupHandler : IRequestHandler<GetUserGroupQuery, UserGroupDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetUserGroupHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<UserGroupDto?> Handle(GetUserGroupQuery request, CancellationToken cancellationToken)
    {
        var group = await _unitOfWork.UserGroups.GetByIdAsync(request.GroupId, cancellationToken);
        if (group == null || group.CompanyId != request.CompanyId) return null;
        return UserGroupMapper.ToDto(group);
    }
}
