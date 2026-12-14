using Lesiba.TrainingSolution.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Lesiba.TrainingSolution.Data;

public class LesibaDbContext(DbContextOptions<LesibaDbContext> options)
    : IdentityDbContext<LesibaUser>(options)
{
    public DbSet<Learner> Learners => Set<Learner>();
    public DbSet<LearnerDocument> LearnerDocuments => Set<LearnerDocument>();
    public DbSet<Assessor> Assessors => Set<Assessor>();
    public DbSet<AssessorDocument> AssessorDocuments => Set<AssessorDocument>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CourseModule> CourseModules => Set<CourseModule>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Learner>().HasIndex(x => x.IdentityNumber).IsUnique().HasFilter("[IdentityNumber] IS NOT NULL");
        builder.Entity<Learner>().HasIndex(x => x.Email);
        builder.Entity<Assessor>().HasIndex(x => x.RegistrationNumber).IsUnique();
        builder.Entity<Course>().HasIndex(x => new { x.Code, x.Name });
        builder.Entity<LearnerDocument>().HasOne(x => x.Learner).WithMany(x => x.Documents)
            .HasForeignKey(x => x.LearnerId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<AssessorDocument>().HasOne(x => x.Assessor).WithMany(x => x.Documents)
            .HasForeignKey(x => x.AssessorId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<CourseModule>().HasOne(x => x.Course).WithMany(x => x.Modules)
            .HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<AuditEntry>().HasIndex(x => x.CreatedAt);
    }
}