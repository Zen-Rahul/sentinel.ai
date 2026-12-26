using FraudSentinel.AI.MCP.Banking.Models;
using Microsoft.EntityFrameworkCore;

namespace FraudSentinel.AI.MCP.Banking.Data;

public sealed class FraudDbContext : DbContext
{
    public FraudDbContext(DbContextOptions<FraudDbContext> options) : base(options) { }

    public DbSet<FraudEventRecord> FraudEvents => Set<FraudEventRecord>();
    public DbSet<TransactionContextRecord> TransactionContexts => Set<TransactionContextRecord>();
    public DbSet<AccountRiskSnapshot> AccountRiskSnapshots => Set<AccountRiskSnapshot>();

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

        modelBuilder.Entity<TransactionContextRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TransactionId).HasMaxLength(64);
            entity.Property(x => x.AccountId).HasMaxLength(64);
            entity.Property(x => x.Currency).HasMaxLength(8);
            entity.Property(x => x.TransactionType).HasMaxLength(32);
            entity.Property(x => x.Channel).HasMaxLength(32);
            entity.HasIndex(x => x.TransactionId).IsUnique();
            entity.HasData(
                new TransactionContextRecord { Id = 1, TransactionId = "tx-9001", AccountId = "acc-9001", Amount = 5000.00m, Currency = "USD", TransactionType = "transfer", Channel = "online", IsInternational = true, BeneficiaryIsNew = true },
                new TransactionContextRecord { Id = 2, TransactionId = "tx-9002", AccountId = "acc-9002", Amount = 45.00m, Currency = "USD", TransactionType = "debit", Channel = "pos", IsInternational = false, BeneficiaryIsNew = false }
            );
        });

        modelBuilder.Entity<AccountRiskSnapshot>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AccountId).HasMaxLength(64);
            entity.Property(x => x.PreviousCountry).HasMaxLength(8);
            entity.Property(x => x.CurrentCountry).HasMaxLength(8);
            entity.HasIndex(x => x.AccountId).IsUnique();
            entity.HasData(
                new AccountRiskSnapshot { Id = 1, AccountId = "acc-9001", AccountAgeDays = 20, AverageTransactionAmount = 120.00m, TransactionsLast24Hours = 18, TotalAmountLast24Hours = 4200.00m, DailyLimit = 3000.00m, FailedPinAttemptsLastHour = 3, IsNewDevice = true, LocationChangedRapidly = true, PreviousCountry = "US", CurrentCountry = "RO" },
                new AccountRiskSnapshot { Id = 2, AccountId = "acc-9002", AccountAgeDays = 900, AverageTransactionAmount = 60.00m, TransactionsLast24Hours = 2, TotalAmountLast24Hours = 90.00m, DailyLimit = 2000.00m, FailedPinAttemptsLastHour = 0, IsNewDevice = false, LocationChangedRapidly = false, PreviousCountry = "US", CurrentCountry = "US" }
            );
        });
    }
}
