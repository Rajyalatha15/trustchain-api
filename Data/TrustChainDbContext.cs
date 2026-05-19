using Microsoft.EntityFrameworkCore;
using TrustChain.API.Models;

namespace TrustChain.API.Data;

public class TrustChainDbContext : DbContext
{
    public TrustChainDbContext(DbContextOptions<TrustChainDbContext> options)
        : base(options) { }

    public DbSet<Worker> Workers { get; set; }
    public DbSet<Platform> Platforms { get; set; }
    public DbSet<WorkerCredential> WorkerCredentials { get; set; }
    public DbSet<TrustScore> TrustScores { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ── Worker ───────────────────────────────────────────
        modelBuilder.Entity<Worker>()
            .HasIndex(w => w.Email)
            .IsUnique();

        // ── WorkerCredential → Worker ────────────────────────
        modelBuilder.Entity<WorkerCredential>()
            .HasOne(wc => wc.Worker)
            .WithMany(w => w.Credentials)
            .HasForeignKey(wc => wc.WorkerId)
            .OnDelete(DeleteBehavior.Cascade);

        // ── WorkerCredential → Platform ──────────────────────
        modelBuilder.Entity<WorkerCredential>()
            .HasOne(wc => wc.Platform)
            .WithMany(p => p.Credentials)
            .HasForeignKey(wc => wc.PlatformId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── TrustScore one-to-one ────────────────────────────
        modelBuilder.Entity<TrustScore>()
            .HasOne(ts => ts.Worker)
            .WithOne(w => w.TrustScore)
            .HasForeignKey<TrustScore>(ts => ts.WorkerId);

        // ── AuditLog → Worker ────────────────────────────────
        modelBuilder.Entity<AuditLog>()
            .HasOne(a => a.Worker)
            .WithMany(w => w.AuditLogs)
            .HasForeignKey(a => a.WorkerId)
            .OnDelete(DeleteBehavior.Cascade);

        // ── Precision ────────────────────────────────────────
        modelBuilder.Entity<WorkerCredential>()
            .Property(wc => wc.Rating).HasPrecision(3, 2);

        modelBuilder.Entity<TrustScore>()
            .Property(ts => ts.AggregateScore).HasPrecision(5, 2);

        // ── Seed Platforms ───────────────────────────────────
        modelBuilder.Entity<Platform>().HasData(
            new Platform { Id = 1, Name = "Uber", Description = "Ride & Delivery Platform", ApiKey = "uber-api-key-001", IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
            new Platform { Id = 2, Name = "DoorDash", Description = "Food Delivery Platform", ApiKey = "doordash-api-key-002", IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
            new Platform { Id = 3, Name = "Fiverr", Description = "Freelance Services Platform", ApiKey = "fiverr-api-key-003", IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
            new Platform { Id = 4, Name = "Upwork", Description = "Professional Freelance Platform", ApiKey = "upwork-api-key-004", IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
            new Platform { Id = 5, Name = "Instacart", Description = "Grocery Delivery Platform", ApiKey = "instacart-api-key-005", IsActive = true, CreatedAt = new DateTime(2024, 1, 1) }
        );
    }
}