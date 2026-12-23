using Microsoft.EntityFrameworkCore;
using SkillSwap.Models;

namespace SkillSwap.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<UserSkill> UserSkills => Set<UserSkill>();
    public DbSet<SwapRequest> SwapRequests => Set<SwapRequest>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Report> Reports => Set<Report>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        // Save every enum as readable text instead of a number
        builder.Properties<UserRole>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<UserStatus>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<SkillCategory>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<UserSkillType>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<SkillLevel>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<SessionMode>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<RequestStatus>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<SessionStatus>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<ReportStatus>().HaveConversion<string>().HaveMaxLength(20);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ----- Unique values -----
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Skill>().HasIndex(s => s.Name).IsUnique();
        modelBuilder.Entity<UserSkill>().HasIndex(us => new { us.UserId, us.SkillId }).IsUnique();
        modelBuilder.Entity<Rating>().HasIndex(r => new { r.SessionId, r.RaterId }).IsUnique();

        // ----- User 1..* UserSkill *..1 Skill -----
        modelBuilder.Entity<UserSkill>()
            .HasOne(us => us.User).WithMany(u => u.UserSkills)
            .HasForeignKey(us => us.UserId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<UserSkill>()
            .HasOne(us => us.Skill).WithMany(s => s.UserSkills)
            .HasForeignKey(us => us.SkillId).OnDelete(DeleteBehavior.Restrict);

        // ----- SwapRequest: two users and two skills -----
        modelBuilder.Entity<SwapRequest>()
            .HasOne(r => r.Sender).WithMany(u => u.SentRequests)
            .HasForeignKey(r => r.SenderId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<SwapRequest>()
            .HasOne(r => r.Receiver).WithMany(u => u.ReceivedRequests)
            .HasForeignKey(r => r.ReceiverId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<SwapRequest>()
            .HasOne(r => r.SkillWanted).WithMany()
            .HasForeignKey(r => r.SkillWantedId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<SwapRequest>()
            .HasOne(r => r.SkillOffered).WithMany()
            .HasForeignKey(r => r.SkillOfferedId).OnDelete(DeleteBehavior.Restrict);

        // ----- SwapRequest 1..0-1 Session -----
        modelBuilder.Entity<Session>()
            .HasOne(s => s.SwapRequest).WithOne(r => r.Session)
            .HasForeignKey<Session>(s => s.SwapRequestId).OnDelete(DeleteBehavior.Cascade);

        // ----- Session 1..0-2 Rating -----
        modelBuilder.Entity<Rating>()
            .HasOne(r => r.Session).WithMany(s => s.Ratings)
            .HasForeignKey(r => r.SessionId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Rating>()
            .HasOne(r => r.Rater).WithMany(u => u.RatingsGiven)
            .HasForeignKey(r => r.RaterId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Rating>()
            .HasOne(r => r.RatedUser).WithMany(u => u.RatingsReceived)
            .HasForeignKey(r => r.RatedUserId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Rating>()
            .ToTable(t => t.HasCheckConstraint("CK_Ratings_Stars", "Stars BETWEEN 1 AND 5"));

        // ----- Message: sender and receiver -----
        modelBuilder.Entity<Message>()
            .HasOne(m => m.Sender).WithMany(u => u.SentMessages)
            .HasForeignKey(m => m.SenderId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Message>()
            .HasOne(m => m.Receiver).WithMany(u => u.ReceivedMessages)
            .HasForeignKey(m => m.ReceiverId).OnDelete(DeleteBehavior.Restrict);

        // ----- Report: reporter and reported user -----
        modelBuilder.Entity<Report>()
            .HasOne(r => r.Reporter).WithMany(u => u.ReportsFiled)
            .HasForeignKey(r => r.ReporterId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Report>()
            .HasOne(r => r.ReportedUser).WithMany(u => u.ReportsReceived)
            .HasForeignKey(r => r.ReportedUserId).OnDelete(DeleteBehavior.Restrict);

        // ----- Sample data -----
        SeedData.Apply(modelBuilder);
    }
}
