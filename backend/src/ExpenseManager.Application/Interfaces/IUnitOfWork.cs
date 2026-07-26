namespace ExpenseManager.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    ICompanyRepository Companies { get; }
    IRefreshTokenRepository RefreshTokens { get; }
    IExpenseRepository Expenses { get; }
    IExpenseReportRepository ExpenseReports { get; }
    IExpensePoliciesRepository ExpensePolicies { get; }
    IApprovalsRepository Approvals { get; }
    ICustomerRepository Customers { get; }
    ICustomerTypeRepository CustomerTypes { get; }
    IProductRepository Products { get; }
    IProductCategoryRepository ProductCategories { get; }
    IVisitRepository Visits { get; }
    IVisitProjectRepository VisitProjects { get; }
    IFieldSessionRepository FieldSessions { get; }
    ILocationPingRepository LocationPings { get; }
    IOrderRepository Orders { get; }
    IVisitEvidenceRepository VisitEvidences { get; }
    IInvoiceRepository Invoices { get; }
    IPortfolioPaymentRepository PortfolioPayments { get; }
    ISurveyRepository Surveys { get; }
    ISurveyResponseRepository SurveyResponses { get; }
    IUserGroupRepository UserGroups { get; }
    IExpenseCategoriesRepository ExpenseCategories { get; }
    ISecurityPolicyRepository SecurityPolicies { get; }
    IEmailOtpRepository EmailOtpCodes { get; }
    IAuditLogRepository AuditLogs { get; }
    IRolePermissionRepository RolePermissions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
