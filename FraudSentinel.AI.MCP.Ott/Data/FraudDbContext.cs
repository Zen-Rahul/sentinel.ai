using FraudSentinel.AI.MCP.Ott.Models;
using Microsoft.EntityFrameworkCore;

namespace FraudSentinel.AI.MCP.Ott.Data;

public sealed class FraudDbContext : DbContext
{
    public FraudDbContext(DbContextOptions<FraudDbContext> options) : base(options) { }

    public DbSet<FraudEventRecord> FraudEvents => Set<FraudEventRecord>();
    public DbSet<OttAccountSnapshot> OttAccountSnapshots => Set<OttAccountSnapshot>();
    public DbSet<OttLoginSignal> OttLoginSignals => Set<OttLoginSignal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FraudEventRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AssessmentId).HasMaxLength(64);
            entity.Property(x => x.Domain).HasMaxLength(32);
            entity.Property(x => x.SubjectId).HasMaxLength(128);
            entity.Property(x => x.RiskLevel).HasMaxLength(32);
            entity.Property(x => x.RecommendedAction).HasMaxLength(32);
            entity.Property(x => x.Summary).HasMaxLength(1000);
        });

        modelBuilder.Entity<OttAccountSnapshot>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AccountId).HasMaxLength(64);
            entity.Property(x => x.UserId).HasMaxLength(64);
            entity.Property(x => x.Plan).HasMaxLength(64);
            entity.HasIndex(x => x.AccountId).IsUnique();
            entity.HasData(
                new OttAccountSnapshot { Id = 1, AccountId = "acct-1001", UserId = "u-1001", Plan = "Premium", MaxAllowedStreams = 2, ActiveStreams = 3, KnownDevicesCsv = "tv-livingroom-01,phone-rahul-01", RecentCountriesCsv = "IN,US" },
                new OttAccountSnapshot { Id = 2, AccountId = "acct-1002", UserId = "u-1002", Plan = "Standard", MaxAllowedStreams = 1, ActiveStreams = 1, KnownDevicesCsv = "phone-ana-01", RecentCountriesCsv = "US" }
            );
        });

        modelBuilder.Entity<OttLoginSignal>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AccountId).HasMaxLength(64);
            entity.Property(x => x.LastLoginCountry).HasMaxLength(8);
            entity.Property(x => x.PreviousCountry).HasMaxLength(8);
            entity.HasIndex(x => x.AccountId).IsUnique();
            entity.HasData(
                new OttLoginSignal { Id = 1, AccountId = "acct-1001", FailedLoginAttemptsLastHour = 6, DistinctCountriesLast24Hours = 3, DistinctIpsLast24Hours = 9, LastLoginCountry = "IN", PreviousCountry = "US", LocationChangedRapidly = true, IsNewDevice = true, LastSeenUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new OttLoginSignal { Id = 2, AccountId = "acct-1002", FailedLoginAttemptsLastHour = 0, DistinctCountriesLast24Hours = 1, DistinctIpsLast24Hours = 1, LastLoginCountry = "US", PreviousCountry = "US", LocationChangedRapidly = false, IsNewDevice = false, LastSeenUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );
        });
    }
}
