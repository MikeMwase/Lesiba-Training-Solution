using Lesiba.TrainingSolution.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Lesiba.TrainingSolution.Data;

public class LesibaDbContext(DbContextOptions<LesibaDbContext> options) : IdentityDbContext<LesibaUser>(options)
{
    public DbSet<Learner> Learners => Set<Learner>();
    public DbSet<LearnerDocument> LearnerDocuments => Set<LearnerDocument>();
    public DbSet<Assessor> Assessors => Set<Assessor>();
    public DbSet<AssessorDocument> AssessorDocuments => Set<AssessorDocument>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CourseCategory> CourseCategories => Set<CourseCategory>();
    public DbSet<CourseModule> CourseModules => Set<CourseModule>();
    public DbSet<WorkplacePlacement> WorkplacePlacements => Set<WorkplacePlacement>();
    public DbSet<GovernmentGrant> GovernmentGrants => Set<GovernmentGrant>();
    public DbSet<GrantProgramme> GrantProgrammes => Set<GrantProgramme>();
    public DbSet<StudentGrantProgramme> StudentGrantProgrammes => Set<StudentGrantProgramme>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Learner>().HasIndex(x => x.RegistrationNumber).IsUnique();
        b.Entity<Learner>().HasIndex(x => x.IdentificationNumber).IsUnique();
        b.Entity<Assessor>().HasIndex(x => x.RegistrationNumber).IsUnique();
        b.Entity<Assessor>().HasOne<LesibaUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<Course>().HasIndex(x => x.SaqaId).IsUnique().HasFilter("[SaqaId] IS NOT NULL");
        b.Entity<Course>().HasIndex(x => x.ProgrammeCode).IsUnique();
        b.Entity<CourseCategory>().HasIndex(x => x.Name).IsUnique();
        b.Entity<Course>().HasOne(x => x.Category).WithMany(x => x.Courses).HasForeignKey(x => x.CourseCategoryId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<CourseModule>().HasOne(x => x.Course).WithMany(x => x.Modules).HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Learner>().HasMany(x => x.EnrolledCourses).WithMany(x => x.StudentEnrollments);
        b.Entity<Learner>().HasOne(x => x.SelectedCourse).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<Assessor>().HasMany(x => x.Courses).WithMany(x => x.Assessors);
        b.Entity<WorkplacePlacement>().HasMany(x => x.Learners).WithOne(x => x.WorkplacePlacement).HasForeignKey(x => x.WorkplacePlacementId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<LearnerDocument>().HasOne(x => x.Learner).WithMany(x => x.Documents).HasForeignKey(x => x.LearnerId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<AssessorDocument>().HasOne(x => x.Assessor).WithMany(x => x.Documents).HasForeignKey(x => x.AssessorId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<GovernmentGrant>().HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<GovernmentGrant>().HasMany(x => x.WorkplaceCourses).WithMany();
        b.Entity<GrantProgramme>().HasOne(x => x.GovernmentGrant).WithMany(x => x.Programmes).HasForeignKey(x => x.GovernmentGrantId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<StudentGrantProgramme>().HasKey(x => new { x.LearnerId, x.GrantProgrammeId });
        b.Entity<StudentGrantProgramme>().HasOne(x => x.Learner).WithMany(x => x.GrantProgrammes).HasForeignKey(x => x.LearnerId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<StudentGrantProgramme>().HasOne(x => x.GrantProgramme).WithMany(x => x.StudentLinks).HasForeignKey(x => x.GrantProgrammeId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<AuditEntry>().HasIndex(x => x.CreatedAt);
    }
}