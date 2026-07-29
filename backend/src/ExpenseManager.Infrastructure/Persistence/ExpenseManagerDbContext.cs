using ExpenseManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManager.Infrastructure.Persistence;

public class ExpenseManagerDbContext : DbContext
{
    public ExpenseManagerDbContext(DbContextOptions<ExpenseManagerDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<ExpenseReport> ExpenseReports { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<ExpensePolicy> ExpensePolicies { get; set; }
    public DbSet<Approval> Approvals { get; set; }
    public DbSet<SyncQueue> SyncQueues { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<CustomerType> CustomerTypes { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<ProductVariant> ProductVariants { get; set; }
    public DbSet<Visit> Visits { get; set; }
    public DbSet<VisitProject> VisitProjects { get; set; }
    public DbSet<FieldSession> FieldSessions { get; set; }
    public DbSet<LocationPing> LocationPings { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<VisitEvidence> VisitEvidences { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<PortfolioPayment> PortfolioPayments { get; set; }
    public DbSet<Survey> Surveys { get; set; }
    public DbSet<SurveyQuestion> SurveyQuestions { get; set; }
    public DbSet<SurveyResponse> SurveyResponses { get; set; }
    public DbSet<SurveyAnswer> SurveyAnswers { get; set; }
    public DbSet<SurveyAssignment> SurveyAssignments { get; set; }
    public DbSet<UserGroup> UserGroups { get; set; }
    public DbSet<UserGroupMember> UserGroupMembers { get; set; }
    public DbSet<ExpenseCategory> ExpenseCategories { get; set; }
    public DbSet<SecurityPolicy> SecurityPolicies { get; set; }
    public DbSet<EmailOtpCode> EmailOtpCodes { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        // Npgsql requires DateTime with Kind=Utc for 'timestamp with time zone' columns.
        // Values coming from date-only inputs (e.g. <input type="date">) deserialize with
        // Kind=Unspecified, so we normalize every DateTime/DateTime? property here instead
        // of patching each handler individually.
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.DeviceId).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Zone).HasMaxLength(100);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasOne(e => e.Company)
                .WithMany(c => c.Users)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Company configuration
        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.Property(e => e.TaxId).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.TaxId).IsUnique();
        });

        // ExpenseReport configuration
        modelBuilder.Entity<ExpenseReport>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(256);
            entity.HasOne(e => e.User)
                .WithMany(u => u.ExpenseReports)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.UserId, e.Status });
        });

        // Expense configuration
        modelBuilder.Entity<Expense>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Amount).HasColumnType("numeric(18,2)");
            entity.Property(e => e.Currency).HasMaxLength(3);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.KmTraveled).HasColumnType("numeric(10,2)");
            entity.HasOne(e => e.Report)
                .WithMany(r => r.Expenses)
                .HasForeignKey(e => e.ReportId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.ReportId, e.Category });
            entity.HasOne(e => e.Visit)
                .WithMany()
                .HasForeignKey(e => e.VisitId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ExpensePolicy configuration
        modelBuilder.Entity<ExpensePolicy>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
            entity.Property(e => e.MaxDailyAmount).HasColumnType("numeric(18,2)");
            entity.Property(e => e.MaxPerExpense).HasColumnType("numeric(18,2)");
            entity.Property(e => e.RequiresReceiptAbove).HasColumnType("numeric(18,2)");
            entity.HasOne(e => e.Company)
                .WithMany(c => c.Policies)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.CompanyId, e.Category }).IsUnique();
        });

        // ExpenseCategory configuration
        modelBuilder.Entity<ExpenseCategory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Label).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Icon).HasMaxLength(100);
            entity.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.CompanyId, e.Name }).IsUnique();
        });

        // ProductCategory configuration
        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.CompanyId, e.Name }).IsUnique();
        });

        // ProductVariant configuration
        modelBuilder.Entity<ProductVariant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Sku).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("numeric(18,2)");
            entity.Property(e => e.Attributes)
                .HasColumnType("jsonb")
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(v, (System.Text.Json.JsonSerializerOptions)null) ?? new())
                .Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<Dictionary<string, string>>(
                    (c1, c2) => c1.SequenceEqual(c2 ?? new()),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.Key.GetHashCode(), v.Value.GetHashCode())),
                    c => new Dictionary<string, string>(c)));
            entity.HasOne(e => e.Product).WithMany(p => p.Variants).HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.CompanyId, e.Sku }).IsUnique();
            entity.HasIndex(e => e.ProductId);
        });

        // Approval configuration
        modelBuilder.Entity<Approval>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Comment).HasMaxLength(1000);
            entity.HasOne(e => e.Report)
                .WithMany(r => r.Approvals)
                .HasForeignKey(e => e.ReportId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Approver)
                .WithMany(u => u.Approvals)
                .HasForeignKey(e => e.ApproverId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.ReportId, e.CreatedAt });
        });

        // SyncQueue configuration
        modelBuilder.Entity<SyncQueue>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PayloadJson).IsRequired();
            entity.HasOne(e => e.User)
                .WithMany(u => u.SyncQueues)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UserId, e.SyncedAt });
        });

        // RefreshToken configuration
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Token).IsRequired().HasMaxLength(500);
            entity.HasOne(e => e.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UserId, e.ExpiresAt });
            entity.HasIndex(e => e.Token).IsUnique();
        });

        // Customer configuration
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.Property(e => e.DocumentNumber).HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.ContactEmail).HasMaxLength(256);
            entity.Property(e => e.Zone).HasMaxLength(100);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Latitude).HasColumnType("numeric(10,6)");
            entity.Property(e => e.Longitude).HasColumnType("numeric(10,6)");
            entity.HasOne(e => e.Company)
                .WithMany(c => c.Customers)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.AssignedAgent)
                .WithMany()
                .HasForeignKey(e => e.AssignedAgentId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => new { e.CompanyId, e.IsActive });
            entity.HasIndex(e => new { e.CompanyId, e.Type });
        });

        // CustomerType configuration
        modelBuilder.Entity<CustomerType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Label).IsRequired().HasMaxLength(100);
            entity.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.CompanyId, e.Name }).IsUnique();
        });

        // Survey configuration
        modelBuilder.Entity<Survey>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.HasIndex(e => new { e.CompanyId, e.IsActive });
        });

        modelBuilder.Entity<SurveyQuestion>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Text).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.OptionsJson).HasMaxLength(4000);
            entity.HasOne(e => e.Survey).WithMany(s => s.Questions).HasForeignKey(e => e.SurveyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.SurveyId, e.Order });
        });

        modelBuilder.Entity<SurveyResponse>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Survey).WithMany(s => s.Responses).HasForeignKey(e => e.SurveyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.FieldAgent).WithMany().HasForeignKey(e => e.FieldAgentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Customer).WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Visit).WithMany().HasForeignKey(e => e.VisitId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => new { e.SurveyId, e.RespondedAt });
        });

        modelBuilder.Entity<SurveyAnswer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Value).HasMaxLength(4000);
            entity.HasOne(e => e.Response).WithMany(r => r.Answers).HasForeignKey(e => e.ResponseId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Question).WithMany(q => q.Answers).HasForeignKey(e => e.QuestionId).OnDelete(DeleteBehavior.Restrict);
        });

        // UserGroup configuration
        modelBuilder.Entity<UserGroup>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.CreatedByUser).WithMany().HasForeignKey(e => e.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.CompanyId, e.Name });
        });

        modelBuilder.Entity<UserGroupMember>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.UserGroup).WithMany(g => g.Members).HasForeignKey(e => e.UserGroupId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.UserGroupId, e.UserId }).IsUnique();
        });

        // SurveyAssignment configuration
        modelBuilder.Entity<SurveyAssignment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Survey).WithMany(s => s.Assignments).HasForeignKey(e => e.SurveyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.UserGroup).WithMany().HasForeignKey(e => e.UserGroupId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => e.SurveyId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.UserGroupId);
        });

        // Invoice configuration
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Amount).HasColumnType("numeric(18,2)");
            entity.Property(e => e.Balance).HasColumnType("numeric(18,2)");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.HasOne(e => e.Customer).WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.CompanyId, e.Status });
            entity.HasIndex(e => new { e.CustomerId, e.DueAt });
        });

        // PortfolioPayment configuration
        modelBuilder.Entity<PortfolioPayment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Amount).HasColumnType("numeric(18,2)");
            entity.Property(e => e.Reference).HasMaxLength(100);
            entity.Property(e => e.EvidenceUrl).HasMaxLength(1000);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.HasOne(e => e.Invoice).WithMany(i => i.Payments).HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Customer).WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.FieldAgent).WithMany().HasForeignKey(e => e.FieldAgentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Visit).WithMany().HasForeignKey(e => e.VisitId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => new { e.CompanyId, e.PaidAt });
        });

        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.Total).HasColumnType("numeric(18,2)");
            entity.HasOne(e => e.Customer).WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.FieldAgent).WithMany().HasForeignKey(e => e.FieldAgentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Visit).WithMany().HasForeignKey(e => e.VisitId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => new { e.CompanyId, e.Status });
            entity.HasIndex(e => new { e.FieldAgentId, e.CreatedAt });
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UnitPrice).HasColumnType("numeric(18,2)");
            entity.Property(e => e.Subtotal).HasColumnType("numeric(18,2)");
            entity.Property(e => e.Sku).IsRequired().HasMaxLength(100);
            entity.Property(e => e.ProductName).IsRequired().HasMaxLength(256);
            entity.Property(e => e.VariantLabel).HasMaxLength(500);
            entity.HasOne(e => e.Order).WithMany(o => o.Items).HasForeignKey(e => e.OrderId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.ProductVariant).WithMany().HasForeignKey(e => e.ProductVariantId).OnDelete(DeleteBehavior.Restrict);
        });

        // VisitEvidence configuration
        modelBuilder.Entity<VisitEvidence>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileUrl).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Latitude).HasColumnType("numeric(10,6)");
            entity.Property(e => e.Longitude).HasColumnType("numeric(10,6)");
            entity.HasOne(e => e.Visit).WithMany().HasForeignKey(e => e.VisitId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.FieldAgent).WithMany().HasForeignKey(e => e.FieldAgentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.VisitId, e.CapturedAt });
        });

        // Visit configuration
        modelBuilder.Entity<Visit>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.CheckInLatitude).HasColumnType("numeric(10,6)");
            entity.Property(e => e.CheckInLongitude).HasColumnType("numeric(10,6)");
            entity.Property(e => e.CheckOutLatitude).HasColumnType("numeric(10,6)");
            entity.Property(e => e.CheckOutLongitude).HasColumnType("numeric(10,6)");
            entity.HasOne(e => e.Customer)
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.FieldAgent)
                .WithMany()
                .HasForeignKey(e => e.FieldAgentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.AssignedByUser)
                .WithMany()
                .HasForeignKey(e => e.AssignedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.VisitProject)
                .WithMany(p => p.Visits)
                .HasForeignKey(e => e.VisitProjectId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => new { e.CompanyId, e.Status });
            entity.HasIndex(e => new { e.FieldAgentId, e.CreatedAt });
            entity.HasIndex(e => new { e.VisitProjectId, e.ScheduledStart });
        });

        // VisitProject configuration
        modelBuilder.Entity<VisitProject>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.HasOne(e => e.Company)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.CreatedByUser)
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.CompanyId, e.Status });
        });

        // FieldSession configuration
        modelBuilder.Entity<FieldSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.StartLatitude).HasColumnType("numeric(10,6)");
            entity.Property(e => e.StartLongitude).HasColumnType("numeric(10,6)");
            entity.Property(e => e.EndLatitude).HasColumnType("numeric(10,6)");
            entity.Property(e => e.EndLongitude).HasColumnType("numeric(10,6)");
            entity.HasOne(e => e.FieldAgent)
                .WithMany()
                .HasForeignKey(e => e.FieldAgentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.CompanyId, e.Status });
            entity.HasIndex(e => new { e.FieldAgentId, e.StartedAt });
        });

        // LocationPing configuration
        modelBuilder.Entity<LocationPing>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Latitude).HasColumnType("numeric(10,6)");
            entity.Property(e => e.Longitude).HasColumnType("numeric(10,6)");
            entity.HasOne(e => e.FieldSession)
                .WithMany()
                .HasForeignKey(e => e.FieldSessionId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.FieldAgent)
                .WithMany()
                .HasForeignKey(e => e.FieldAgentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.FieldSessionId, e.RecordedAt });
            entity.HasIndex(e => new { e.CompanyId, e.FieldAgentId, e.RecordedAt });
        });

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Sku).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Price).HasColumnType("numeric(18,2)");
            entity.Property(e => e.Options)
                .HasColumnType("jsonb")
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (System.Text.Json.JsonSerializerOptions)null) ?? new())
                .Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<List<string>>(
                    (c1, c2) => c1.SequenceEqual(c2 ?? new()),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c.ToList()));
            entity.HasOne(e => e.Company)
                .WithMany(c => c.Products)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasMany(e => e.Variants)
                .WithOne(v => v.Product)
                .HasForeignKey(v => v.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.CompanyId, e.Sku }).IsUnique();
            entity.HasIndex(e => new { e.CompanyId, e.IsActive });
            entity.HasIndex(e => new { e.CompanyId, e.CategoryId });
        });

        // SecurityPolicy configuration
        modelBuilder.Entity<SecurityPolicy>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.CompanyId).IsUnique();
        });

        // EmailOtpCode configuration
        modelBuilder.Entity<EmailOtpCode>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CodeHash).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PendingDeviceId).HasMaxLength(200);
            entity.HasOne(e => e.User).WithMany(u => u.OtpCodes).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UserId, e.Purpose, e.ExpiresAt });
        });

        // AuditLog configuration
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UserEmail).HasMaxLength(256);
            entity.Property(e => e.EntityType).HasMaxLength(100);
            entity.Property(e => e.IpAddress).HasMaxLength(64);
            entity.HasIndex(e => new { e.CompanyId, e.CreatedAt });
            entity.HasIndex(e => new { e.CompanyId, e.Action });
            // Supports "everything that happened to entity X" — filtering by EntityType+EntityId
            // without this scans the whole company's audit history.
            entity.HasIndex(e => new { e.CompanyId, e.EntityType, e.EntityId, e.CreatedAt });
        });

        // RolePermission configuration
        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Section).IsRequired().HasMaxLength(100);
            entity.HasOne(e => e.Company).WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.CompanyId, e.Role, e.Section }).IsUnique();
        });
    }
}
