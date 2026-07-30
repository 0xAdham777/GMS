using GMS.DataAccess.Database;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.DatabaseContext
{
    public class GymDbContext : DbContext
    {
        private const string _connectionString = "Server=localhost;Database=GymManagementSystem;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }

        public GymDbContext() : base(new DbContextOptionsBuilder<GymDbContext>()
            .UseSqlServer(_connectionString).Options) { }

        // Core
        public DbSet<Person> Persons { get; set; }
        public DbSet<EmployeeRole> EmployeeRoles { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Member> Members { get; set; }

        // Security
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }

        // Financial
        public DbSet<EmployeeSalary> EmployeeSalaries { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<InvoiceSubscription> InvoiceSubscriptions { get; set; }
        public DbSet<Payment> Payments { get; set; }

        // Inventory
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }

        // Coaching
        public DbSet<SpecializationType> SpecializationTypes { get; set; }
        public DbSet<Coach> Coaches { get; set; }
        public DbSet<CoachSpecialization> CoachSpecializations { get; set; }
        public DbSet<TrainingSession> TrainingSessions { get; set; }
        public DbSet<TrainingSessionMember> TrainingSessionMembers { get; set; }

        // Monitoring
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================================================
            // Persons
            // ============================================================
            modelBuilder.Entity<Person>(entity =>
            {
                entity.HasKey(e => e.PersonID);
                entity.Property(e => e.PersonID).UseIdentityColumn();
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.NationalID).HasMaxLength(30);
                entity.Property(e => e.PicturePath).HasMaxLength(300);
                entity.HasIndex(e => e.PhoneNumber).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.NationalID).IsUnique();
            });

            // ============================================================
            // EmployeeRoles
            // ============================================================
            modelBuilder.Entity<EmployeeRole>(entity =>
            {
                entity.HasKey(e => e.EmployeeRoleID);
                entity.Property(e => e.EmployeeRoleID).UseIdentityColumn();
                entity.Property(e => e.RoleName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(300);
                entity.HasIndex(e => e.RoleName).IsUnique();
            });

            // ============================================================
            // Employees
            // ============================================================
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.EmployeeID);
                entity.Property(e => e.EmployeeID).UseIdentityColumn();
                entity.Property(e => e.HireDate).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasOne(e => e.Person)
                      .WithMany()
                      .HasForeignKey(e => e.PersonID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.EmployeeRole)
                      .WithMany()
                      .HasForeignKey(e => e.EmployeeRoleID)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // ============================================================
            // Members
            // ============================================================
            modelBuilder.Entity<Member>(entity =>
            {
                entity.HasKey(e => e.MemberID);
                entity.Property(e => e.MemberID).UseIdentityColumn();
                entity.Property(e => e.RFIDTagCode).HasMaxLength(100);
                entity.Property(e => e.JoinDate).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasOne(e => e.Person)
                      .WithMany()
                      .HasForeignKey(e => e.PersonID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => e.RFIDTagCode).IsUnique();
            });

            // ============================================================
            // Users
            // ============================================================
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserID);
                entity.Property(e => e.UserID).UseIdentityColumn();
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasOne(e => e.Employee)
                      .WithMany()
                      .HasForeignKey(e => e.EmployeeID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.EmployeeID).IsUnique();
            });

            // ============================================================
            // Roles
            // ============================================================
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.RoleID);
                entity.Property(e => e.RoleID).UseIdentityColumn();
                entity.Property(e => e.RoleName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(300);
                entity.HasIndex(e => e.RoleName).IsUnique();
            });

            // ============================================================
            // Permissions
            // ============================================================
            modelBuilder.Entity<Permission>(entity =>
            {
                entity.HasKey(e => e.PermissionID);
                entity.Property(e => e.PermissionID).UseIdentityColumn();
                entity.Property(e => e.PermissionName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(300);
                entity.HasIndex(e => e.PermissionName).IsUnique();
            });

            // ============================================================
            // UserRoles
            // ============================================================
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.HasKey(e => e.UserRoleID);
                entity.Property(e => e.UserRoleID).UseIdentityColumn();

                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.Role)
                      .WithMany()
                      .HasForeignKey(e => e.RoleID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.UserID, e.RoleID }).IsUnique();
            });

            // ============================================================
            // RolePermissions
            // ============================================================
            modelBuilder.Entity<RolePermission>(entity =>
            {
                entity.HasKey(e => e.RolePermissionID);
                entity.Property(e => e.RolePermissionID).UseIdentityColumn();

                entity.HasOne(e => e.Role)
                      .WithMany()
                      .HasForeignKey(e => e.RoleID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.Permission)
                      .WithMany()
                      .HasForeignKey(e => e.PermissionID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.RoleID, e.PermissionID }).IsUnique();
            });

            // ============================================================
            // UserPermissions
            // ============================================================
            modelBuilder.Entity<UserPermission>(entity =>
            {
                entity.HasKey(e => e.UserPermissionID);
                entity.Property(e => e.UserPermissionID).UseIdentityColumn();

                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.Permission)
                      .WithMany()
                      .HasForeignKey(e => e.PermissionID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.UserID, e.PermissionID }).IsUnique();
            });

            // ============================================================
            // EmployeeSalaries
            // ============================================================
            modelBuilder.Entity<EmployeeSalary>(entity =>
            {
                entity.HasKey(e => e.EmployeeSalaryID);
                entity.Property(e => e.EmployeeSalaryID).UseIdentityColumn();
                entity.Property(e => e.Salary).HasColumnType("decimal(10,2)");

                entity.HasOne(e => e.Employee)
                      .WithMany()
                      .HasForeignKey(e => e.EmployeeID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(e => e.CreatedByUserID)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // ============================================================
            // SubscriptionPlans
            // ============================================================
            modelBuilder.Entity<SubscriptionPlan>(entity =>
            {
                entity.HasKey(e => e.SubscriptionPlanID);
                entity.Property(e => e.SubscriptionPlanID).UseIdentityColumn();
                entity.Property(e => e.PlanName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Description).HasMaxLength(300);
            });

            // ============================================================
            // Subscriptions
            // ============================================================
            modelBuilder.Entity<Subscription>(entity =>
            {
                entity.HasKey(e => e.SubscriptionID);
                entity.Property(e => e.SubscriptionID).UseIdentityColumn();
                entity.Property(e => e.Status);

                entity.HasOne(e => e.Member)
                      .WithMany()
                      .HasForeignKey(e => e.MemberID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.SubscriptionPlan)
                      .WithMany()
                      .HasForeignKey(e => e.SubscriptionPlanID)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // ============================================================
            // Attendances
            // ============================================================
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.HasKey(e => e.AttendanceID);
                entity.Property(e => e.AttendanceID).UseIdentityColumn();
                entity.Property(e => e.AttendanceDate).HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.Member)
                      .WithMany()
                      .HasForeignKey(e => e.MemberID)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // ============================================================
            // ProductCategories
            // ============================================================
            modelBuilder.Entity<ProductCategory>(entity =>
            {
                entity.HasKey(e => e.ProductCategoryID);
                entity.Property(e => e.ProductCategoryID).UseIdentityColumn();
                entity.Property(e => e.CategoryName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(300);
                entity.HasIndex(e => e.CategoryName).IsUnique();
            });

            // ============================================================
            // Products
            // ============================================================
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductID);
                entity.Property(e => e.ProductID).UseIdentityColumn();
                entity.Property(e => e.ProductName).IsRequired().HasMaxLength(150);
                entity.Property(e => e.PurchasePrice).HasColumnType("decimal(10,2)");
                entity.Property(e => e.SellingPrice).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Description).HasMaxLength(300);

                entity.HasOne(e => e.ProductCategory)
                      .WithMany()
                      .HasForeignKey(e => e.ProductCategoryID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => e.ProductName).IsUnique();
            });

            // ============================================================
            // Invoices
            // ============================================================
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(e => e.InvoiceID);
                entity.Property(e => e.InvoiceID).UseIdentityColumn();
                entity.Property(e => e.InvoiceDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(10,2)");
                entity.Property(e => e.DiscountAmount).HasColumnType("decimal(10,2)").HasDefaultValue(0m);

                entity.HasOne(e => e.Person)
                      .WithMany()
                      .HasForeignKey(e => e.PersonID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(e => e.CreatedByUserID)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // ============================================================
            // InvoiceItems
            // ============================================================
            modelBuilder.Entity<InvoiceItem>(entity =>
            {
                entity.HasKey(e => e.InvoiceItemID);
                entity.Property(e => e.InvoiceItemID).UseIdentityColumn();
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");

                entity.HasOne(e => e.Invoice)
                      .WithMany()
                      .HasForeignKey(e => e.InvoiceID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.Product)
                      .WithMany()
                      .HasForeignKey(e => e.ProductID)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // ============================================================
            // InvoiceSubscriptions
            // ============================================================
            modelBuilder.Entity<InvoiceSubscription>(entity =>
            {
                entity.HasKey(e => e.InvoiceSubscriptionID);
                entity.Property(e => e.InvoiceSubscriptionID).UseIdentityColumn();
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");

                entity.HasOne(e => e.Invoice)
                      .WithMany()
                      .HasForeignKey(e => e.InvoiceID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.SubscriptionPlan)
                      .WithMany()
                      .HasForeignKey(e => e.SubscriptionPlanID)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // ============================================================
            // Payments
            // ============================================================
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.PaymentID);
                entity.Property(e => e.PaymentID).UseIdentityColumn();
                entity.Property(e => e.PaymentAmount).HasColumnType("decimal(10,2)");
                entity.Property(e => e.PaymentDate).HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.Invoice)
                      .WithMany()
                      .HasForeignKey(e => e.InvoiceID)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // ============================================================
            // InventoryTransactions
            // ============================================================
            modelBuilder.Entity<InventoryTransaction>(entity =>
            {
                entity.HasKey(e => e.InventoryTransactionID);
                entity.Property(e => e.InventoryTransactionID).UseIdentityColumn();
                entity.Property(e => e.TransactionDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Notes).HasMaxLength(300);

                entity.HasOne(e => e.Product)
                      .WithMany()
                      .HasForeignKey(e => e.ProductID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(e => e.CreatedByUserID)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // ============================================================
            // SpecializationTypes
            // ============================================================
            modelBuilder.Entity<SpecializationType>(entity =>
            {
                entity.HasKey(e => e.SpecializationTypeID);
                entity.Property(e => e.SpecializationTypeID).UseIdentityColumn();
                entity.Property(e => e.SpecializationName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(300);
                entity.HasIndex(e => e.SpecializationName).IsUnique();
            });

            // ============================================================
            // Coaches
            // ============================================================
            modelBuilder.Entity<Coach>(entity =>
            {
                entity.HasKey(e => e.CoachID);
                entity.Property(e => e.CoachID).UseIdentityColumn();
                entity.Property(e => e.Bio).HasMaxLength(500);

                entity.HasOne(e => e.Employee)
                      .WithMany()
                      .HasForeignKey(e => e.EmployeeID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => e.EmployeeID).IsUnique();
            });

            // ============================================================
            // CoachSpecializations
            // ============================================================
            modelBuilder.Entity<CoachSpecialization>(entity =>
            {
                entity.HasKey(e => e.CoachSpecializationID);
                entity.Property(e => e.CoachSpecializationID).UseIdentityColumn();

                entity.HasOne(e => e.Coach)
                      .WithMany()
                      .HasForeignKey(e => e.CoachID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.SpecializationType)
                      .WithMany()
                      .HasForeignKey(e => e.SpecializationTypeID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.CoachID, e.SpecializationTypeID }).IsUnique();
            });

            // ============================================================
            // TrainingSessions
            // ============================================================
            modelBuilder.Entity<TrainingSession>(entity =>
            {
                entity.HasKey(e => e.TrainingSessionID);
                entity.Property(e => e.TrainingSessionID).UseIdentityColumn();
                entity.Property(e => e.SessionName).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Description).HasMaxLength(300);

                entity.HasOne(e => e.Coach)
                      .WithMany()
                      .HasForeignKey(e => e.CoachID)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // ============================================================
            // TrainingSessionMembers
            // ============================================================
            modelBuilder.Entity<TrainingSessionMember>(entity =>
            {
                entity.HasKey(e => e.TrainingSessionMemberID);
                entity.Property(e => e.TrainingSessionMemberID).UseIdentityColumn();
                entity.Property(e => e.JoinDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Status);

                entity.HasOne(e => e.TrainingSession)
                      .WithMany()
                      .HasForeignKey(e => e.TrainingSessionID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.Member)
                      .WithMany()
                      .HasForeignKey(e => e.MemberID)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.TrainingSessionID, e.MemberID }).IsUnique();
            });

            // ============================================================
            // AuditLogs
            // ============================================================
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.AuditLogID);
                entity.Property(e => e.AuditLogID).UseIdentityColumn();
                entity.Property(e => e.TableName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ActionDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Description).HasMaxLength(500);

                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserID)
                      .OnDelete(DeleteBehavior.NoAction);
            });
        }
    }
}
