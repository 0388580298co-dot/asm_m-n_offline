using AIStudyHub.Api.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AIStudyHub.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<LessonProgress> LessonProgresses => Set<LessonProgress>();
    public DbSet<DiscussionPost> DiscussionPosts => Set<DiscussionPost>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // These fields are used in a composite index, so they must not map to nvarchar(max).
        b.Entity<Course>().Property(x => x.Category).HasMaxLength(80).IsRequired();
        b.Entity<Course>().Property(x => x.Level).HasMaxLength(40).IsRequired();
        b.Entity<Course>().HasIndex(x => new { x.IsPublished, x.Level, x.Category });

        b.Entity<Course>().HasOne(x => x.Mentor).WithMany().HasForeignKey(x => x.MentorId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Enrollment>().HasIndex(x => new { x.StudentId, x.CourseId }).IsUnique();
        b.Entity<Enrollment>().HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<Enrollment>().HasOne(x => x.Course).WithMany(x => x.Enrollments)
            .HasForeignKey(x => x.CourseId);

        b.Entity<Lesson>().HasIndex(x => new { x.CourseId, x.Order }).IsUnique();
        b.Entity<LessonProgress>().HasIndex(x => new { x.StudentId, x.LessonId }).IsUnique();
        b.Entity<LessonProgress>().HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<LessonProgress>().HasOne(x => x.Lesson).WithMany(x => x.ProgressRecords)
            .HasForeignKey(x => x.LessonId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<DiscussionPost>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<DiscussionPost>().HasOne<Course>().WithMany().HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<RefreshToken>().Property(x => x.TokenHash).HasMaxLength(64);
        b.Entity<RefreshToken>().Property(x => x.UserId).HasMaxLength(450);
        b.Entity<RefreshToken>().Property(x => x.ReplacedByHash).HasMaxLength(64);
        b.Entity<RefreshToken>().HasIndex(x => x.TokenHash).IsUnique();
        b.Entity<Course>().Property(x => x.Price).HasPrecision(18, 2);
    }
}
