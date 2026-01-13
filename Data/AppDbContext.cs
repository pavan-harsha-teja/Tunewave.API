/*using Microsoft.EntityFrameworkCore;
using Tunewave.API.Models;

namespace Tunewave.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<InviteRequest> InviteRequests { get; set; }
        public DbSet<JoiningForm> JoiningForms { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<DiditVerification> DiditVerifications { get; set; }
        public DbSet<SuperAdminUser> SuperAdminUsers { get; set; } = null!;



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // InviteRequest
            // =========================
            modelBuilder.Entity<InviteRequest>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Email)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(x => x.PhoneNumber)
                      .HasMaxLength(20);

                entity.Property(x => x.InviteCode)
                      .HasMaxLength(100);

                entity.Property(x => x.Status)
                      .HasMaxLength(50)
                      .HasDefaultValue("PendingAdminApproval");

                entity.Property(x => x.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(x => x.IsOtpVerified)
                      .HasDefaultValue(false);

                entity.Property(x => x.IsUsed)
                      .HasDefaultValue(false);

                // ✅ ONE-TO-ONE InviteRequest ↔ Registration
                entity.HasOne(i => i.Registration)
                      .WithOne(r => r.InviteRequest)
                      .HasForeignKey<Registration>(r => r.InviteRequestId)
                      .OnDelete(DeleteBehavior.Restrict);

                // ✅ ONE-TO-MANY InviteRequest ↔ JoiningForms
                entity.HasMany(i => i.JoiningForms)
                      .WithOne(j => j.InviteRequest)
                      .HasForeignKey(j => j.InviteRequestId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================
            // Registration
            // =========================
            modelBuilder.Entity<Registration>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Status)
                      .HasMaxLength(50)
                      .HasDefaultValue("Pending");

                entity.Property(x => x.ZohoCustomerId)
                      .HasMaxLength(100);

                entity.Property(x => x.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");
            });

            // =========================
            // JoiningForm
            // =========================
            modelBuilder.Entity<JoiningForm>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.FullName)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(x => x.Gender)
                      .HasMaxLength(20);

                entity.Property(x => x.Address)
                      .HasMaxLength(300);

                entity.Property(x => x.Qualification)
                      .HasMaxLength(150);

                entity.Property(x => x.Status)
                      .HasMaxLength(20)
                      .HasDefaultValue("Pending");

                entity.Property(x => x.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");
            });

            // =========================
            // User
            // =========================
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Email)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(x => x.PasswordHash)
                      .IsRequired();

                entity.Property(x => x.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");
            });

            // =========================
            // AdminUser
            // =========================
            modelBuilder.Entity<AdminUser>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Email)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(x => x.PasswordHash)
                      .IsRequired();

                entity.Property(x => x.IsActive)
                      .HasDefaultValue(true);
            });
        }
    }
}*/
using Microsoft.EntityFrameworkCore;
using Tunewave.API.Models;

namespace Tunewave.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // =========================
        // Unified Users Table
        // =========================
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;

        // =========================
        // Other existing tables
        // =========================
        public DbSet<InviteRequest> InviteRequests { get; set; } = null!;
        public DbSet<JoiningForm> JoiningForms { get; set; } = null!;
        public DbSet<Registration> Registrations { get; set; } = null!;
        public DbSet<DiditVerification> DiditVerifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // Roles Table
            // =========================
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Name)
                      .IsRequired()
                      .HasMaxLength(50);
            });

            // =========================
            // Users Table
            // =========================
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(255);

                entity.HasIndex(u => u.Email)
                      .IsUnique();

                entity.Property(u => u.PasswordHash)
                      .IsRequired();

                entity.Property(u => u.IsActive)
                      .HasDefaultValue(true);

                entity.Property(u => u.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(u => u.PasswordResetOtp)
                      .HasMaxLength(255);

                entity.Property(u => u.IsOtpUsed)
                      .HasDefaultValue(false);

                // One-to-many: User → Role
                entity.HasOne(u => u.Role)
                      .WithMany(r => r.Users)
                      .HasForeignKey(u => u.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================
            // InviteRequest
            // =========================
            modelBuilder.Entity<InviteRequest>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Email)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(x => x.PhoneNumber)
                      .HasMaxLength(20);

                entity.Property(x => x.InviteCode)
                      .HasMaxLength(100);

                entity.Property(x => x.Status)
                      .HasMaxLength(50)
                      .HasDefaultValue("PendingAdminApproval");

                entity.Property(x => x.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(x => x.IsOtpVerified)
                      .HasDefaultValue(false);

                entity.Property(x => x.IsUsed)
                      .HasDefaultValue(false);

                // ONE-TO-ONE InviteRequest ↔ Registration
                entity.HasOne(i => i.Registration)
                      .WithOne(r => r.InviteRequest)
                      .HasForeignKey<Registration>(r => r.InviteRequestId)
                      .OnDelete(DeleteBehavior.Restrict);

                // ONE-TO-MANY InviteRequest ↔ JoiningForms
                entity.HasMany(i => i.JoiningForms)
                      .WithOne(j => j.InviteRequest)
                      .HasForeignKey(j => j.InviteRequestId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================
            // Registration
            // =========================
            modelBuilder.Entity<Registration>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Status)
                      .HasMaxLength(50)
                      .HasDefaultValue("Pending");

                entity.Property(x => x.ZohoCustomerId)
                      .HasMaxLength(100);

                entity.Property(x => x.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");
            });

            // =========================
            // JoiningForm
            // =========================
            modelBuilder.Entity<JoiningForm>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.FullName)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(x => x.Gender)
                      .HasMaxLength(20);

                entity.Property(x => x.Address)
                      .HasMaxLength(300);

                entity.Property(x => x.Qualification)
                      .HasMaxLength(150);

                entity.Property(x => x.Status)
                      .HasMaxLength(20)
                      .HasDefaultValue("Pending");

                entity.Property(x => x.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}

