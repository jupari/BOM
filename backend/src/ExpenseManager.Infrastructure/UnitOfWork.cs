using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Infrastructure.Repositories;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly ExpenseManagerDbContext _context;
    private IUserRepository? _userRepository;
    private ICompanyRepository? _companyRepository;
    private IRefreshTokenRepository? _refreshTokenRepository;
    private IExpenseRepository? _expenseRepository;
    private IExpenseReportRepository? _expenseReportRepository;
    private IExpensePoliciesRepository? _expensePoliciesRepository;
    private IApprovalsRepository? _approvalsRepository;
    private ICustomerRepository? _customerRepository;
    private ICustomerTypeRepository? _customerTypeRepository;
    private IProductRepository? _productRepository;
    private IProductCategoryRepository? _productCategoryRepository;
    private IVisitRepository? _visitRepository;
    private IVisitProjectRepository? _visitProjectRepository;
    private IFieldSessionRepository? _fieldSessionRepository;
    private ILocationPingRepository? _locationPingRepository;
    private IOrderRepository? _orderRepository;
    private IVisitEvidenceRepository? _visitEvidenceRepository;
    private IInvoiceRepository? _invoiceRepository;
    private IPortfolioPaymentRepository? _portfolioPaymentRepository;
    private ISurveyRepository? _surveyRepository;
    private ISurveyResponseRepository? _surveyResponseRepository;
    private IUserGroupRepository? _userGroupRepository;
    private IExpenseCategoriesRepository? _expenseCategoriesRepository;
    private ISecurityPolicyRepository? _securityPolicyRepository;
    private IEmailOtpRepository? _emailOtpRepository;
    private IAuditLogRepository? _auditLogRepository;
    private IRolePermissionRepository? _rolePermissionRepository;

    public UnitOfWork(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public IUserRepository Users => _userRepository ??= new UserRepository(_context);
    public ICompanyRepository Companies => _companyRepository ??= new CompanyRepository(_context);
    public IRefreshTokenRepository RefreshTokens => _refreshTokenRepository ??= new RefreshTokenRepository(_context);
    public IExpenseRepository Expenses => _expenseRepository ??= new ExpenseRepository(_context);
    public IExpenseReportRepository ExpenseReports => _expenseReportRepository ??= new ExpenseReportRepository(_context);
    public IExpensePoliciesRepository ExpensePolicies => _expensePoliciesRepository ??= new ExpensePoliciesRepository(_context);
    public IApprovalsRepository Approvals => _approvalsRepository ??= new ApprovalsRepository(_context);
    public ICustomerRepository Customers => _customerRepository ??= new CustomerRepository(_context);
    public ICustomerTypeRepository CustomerTypes => _customerTypeRepository ??= new CustomerTypeRepository(_context);
    public IProductRepository Products => _productRepository ??= new ProductRepository(_context);
    public IProductCategoryRepository ProductCategories => _productCategoryRepository ??= new ProductCategoryRepository(_context);
    public IVisitRepository Visits => _visitRepository ??= new VisitRepository(_context);
    public IVisitProjectRepository VisitProjects => _visitProjectRepository ??= new VisitProjectRepository(_context);
    public IFieldSessionRepository FieldSessions => _fieldSessionRepository ??= new FieldSessionRepository(_context);
    public ILocationPingRepository LocationPings => _locationPingRepository ??= new LocationPingRepository(_context);
    public IOrderRepository Orders => _orderRepository ??= new OrderRepository(_context);
    public IVisitEvidenceRepository VisitEvidences => _visitEvidenceRepository ??= new VisitEvidenceRepository(_context);
    public IInvoiceRepository Invoices => _invoiceRepository ??= new InvoiceRepository(_context);
    public IPortfolioPaymentRepository PortfolioPayments => _portfolioPaymentRepository ??= new PortfolioPaymentRepository(_context);
    public ISurveyRepository Surveys => _surveyRepository ??= new SurveyRepository(_context);
    public ISurveyResponseRepository SurveyResponses => _surveyResponseRepository ??= new SurveyResponseRepository(_context);
    public IUserGroupRepository UserGroups => _userGroupRepository ??= new UserGroupRepository(_context);
    public IExpenseCategoriesRepository ExpenseCategories => _expenseCategoriesRepository ??= new ExpenseCategoriesRepository(_context);
    public ISecurityPolicyRepository SecurityPolicies => _securityPolicyRepository ??= new SecurityPolicyRepository(_context);
    public IEmailOtpRepository EmailOtpCodes => _emailOtpRepository ??= new EmailOtpRepository(_context);
    public IAuditLogRepository AuditLogs => _auditLogRepository ??= new AuditLogRepository(_context);
    public IRolePermissionRepository RolePermissions => _rolePermissionRepository ??= new RolePermissionRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context?.Dispose();
    }
}
