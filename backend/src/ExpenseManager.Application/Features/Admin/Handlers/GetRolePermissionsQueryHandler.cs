using MediatR;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Features.Admin.Queries;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class GetRolePermissionsQueryHandler : IRequestHandler<GetRolePermissionsQuery, RolePermissionsResponse>
{
    // All sections of the web-admin, matching frontend route keys
    public static readonly string[] AllSections =
    [
        "dashboard",
        "approvals", "expenses", "manage-reports", "reports", "categories", "policies",
        "users", "role-permissions", "security-policy", "audit-logs",
        "customers",
        "products", "orders", "portfolio",
        "field-tracking", "visit-projects",
        "surveys", "user-groups", "insights"
    ];

    private static readonly Dictionary<UserRole, HashSet<string>> Defaults = new()
    {
        [UserRole.Admin] = new(AllSections),
        [UserRole.Approver] = [
            "dashboard",
            "approvals", "expenses", "manage-reports", "reports",
            "customers",
            "orders", "portfolio",
            "field-tracking", "visit-projects",
            "surveys", "user-groups", "insights"
        ],
        [UserRole.Employee] = ["expenses"],
        [UserRole.FieldAgent] = [
            "field-tracking", "visit-projects",
            "customers", "orders", "products", "portfolio", "surveys"
        ],
    };

    private readonly IUnitOfWork _unitOfWork;

    public GetRolePermissionsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<RolePermissionsResponse> Handle(GetRolePermissionsQuery request, CancellationToken cancellationToken)
    {
        var stored = await _unitOfWork.RolePermissions.GetByCompanyIdAsync(request.CompanyId, cancellationToken);

        // If nothing persisted yet, return in-memory defaults
        if (stored.Count == 0)
        {
            return new RolePermissionsResponse
            {
                Permissions = BuildDefaults(request.CompanyId)
                    .Select(p => new RolePermissionDto { Role = p.Role.ToString(), Section = p.Section, IsEnabled = p.IsEnabled })
                    .ToList()
            };
        }

        return new RolePermissionsResponse
        {
            Permissions = stored
                .Select(p => new RolePermissionDto { Role = p.Role.ToString(), Section = p.Section, IsEnabled = p.IsEnabled })
                .ToList()
        };
    }

    public static List<RolePermission> BuildDefaults(Guid companyId)
    {
        return Enum.GetValues<UserRole>()
            .SelectMany(role => AllSections.Select(section => new RolePermission
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                Role = role,
                Section = section,
                IsEnabled = Defaults[role].Contains(section),
                UpdatedAt = DateTime.UtcNow
            }))
            .ToList();
    }
}
