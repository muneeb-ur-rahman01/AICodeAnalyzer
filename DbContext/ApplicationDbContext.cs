using Microsoft.EntityFrameworkCore;
using AICodeAnalyzer.Models;

namespace AICodeAnalyzer.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // =========================
        // DB SETS
        // =========================
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

        public DbSet<Repository> Repositories { get; set; }
        public DbSet<RepositoryBranch> RepositoryBranches { get; set; }

        public DbSet<ScanHistory> ScanHistories { get; set; }
        public DbSet<ScanResult> ScanResults { get; set; }

        public DbSet<CodeIssue> CodeIssues { get; set; }
        public DbSet<SecurityIssue> SecurityIssues { get; set; }
        public DbSet<TechnicalDebt> TechnicalDebts { get; set; }
        public DbSet<RefactoringSuggestion> RefactoringSuggestions { get; set; }

        public DbSet<AIReviewResult> AIReviewResults { get; set; }
        public DbSet<SonarResult> SonarResults { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(x => x.UserId);

                entity.Property(x => x.Email)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(x => x.UserName)
                    .IsRequired()
                    .HasMaxLength(100);
            });
           modelBuilder.Entity<Repository>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(x => x.GitUrl)
                    .IsRequired();

                entity.HasMany(x => x.ScanHistories)
                      .WithOne(x => x.Repository)
                      .HasForeignKey(x => x.RepositoryId)
                      .OnDelete(DeleteBehavior.Cascade);


                entity.HasOne(r => r.User)
          .WithMany()
          .HasForeignKey(r => r.UserId)
          .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ScanHistory>()
     .HasMany(s => s.ScanResults)
     .WithOne(r => r.ScanHistory)
     .HasForeignKey(r => r.ScanHistoryId)
     .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CodeIssue>()
                .Property(x => x.Severity)
                .HasConversion<int>();

            modelBuilder.Entity<CodeIssue>()
                .Property(x => x.IssueType)
                .HasConversion<int>();

            modelBuilder.Entity<SecurityIssue>()
                .Property(x => x.Severity)
                .HasConversion<int>();

            modelBuilder.Entity<TechnicalDebt>()
                .Property(x => x.Severity)
                .HasConversion<int>();
            modelBuilder.Entity<AIReviewResult>()
                .Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}