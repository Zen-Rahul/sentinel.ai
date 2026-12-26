using FraudSentinel.AI.MCP.Commerce.Models;
using Microsoft.EntityFrameworkCore;

namespace FraudSentinel.AI.MCP.Commerce.Data;

public sealed class FraudDbContext : DbContext
{
    public FraudDbContext(DbContextOptions<FraudDbContext> options) : base(options) { }

    public DbSet<FraudEventRecord> FraudEvents => Set<FraudEventRecord>();
    public DbSet<OrderContextRecord> OrderContexts => Set<OrderContextRecord>();
    public DbSet<CustomerOrderSnapshot> CustomerOrderSnapshots => Set<CustomerOrderSnapshot>();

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

        modelBuilder.Entity<OrderContextRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OrderId).HasMaxLength(64);
            entity.Property(x => x.UserId).HasMaxLength(64);
            entity.Property(x => x.Platform).HasMaxLength(64);
            entity.Property(x => x.Currency).HasMaxLength(8);
            entity.Property(x => x.PaymentMethod).HasMaxLength(32);
            entity.HasIndex(x => x.OrderId).IsUnique();
            entity.HasData(
                new OrderContextRecord { Id = 1, OrderId = "ord-2001", UserId = "u-2001", Platform = "marketplace", OrderAmount = 1200.00m, Currency = "USD", ItemCount = 6, PaymentMethod = "card", ShippingAddressIsNew = true, BillingShippingMismatch = true },
                new OrderContextRecord { Id = 2, OrderId = "ord-2002", UserId = "u-2002", Platform = "quick-commerce", OrderAmount = 35.00m, Currency = "USD", ItemCount = 3, PaymentMethod = "wallet", ShippingAddressIsNew = false, BillingShippingMismatch = false }
            );
        });

        modelBuilder.Entity<CustomerOrderSnapshot>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.UserId).HasMaxLength(64);
            entity.HasIndex(x => x.UserId).IsUnique();
            entity.HasData(
                new CustomerOrderSnapshot { Id = 1, UserId = "u-2001", AccountAgeDays = 3, AverageOrderAmount = 80.00m, OrdersLast24Hours = 7, TotalSpendLast24Hours = 1450.00m, CancelledOrdersLast30Days = 4, AddressChangedRecently = true },
                new CustomerOrderSnapshot { Id = 2, UserId = "u-2002", AccountAgeDays = 420, AverageOrderAmount = 28.00m, OrdersLast24Hours = 1, TotalSpendLast24Hours = 35.00m, CancelledOrdersLast30Days = 0, AddressChangedRecently = false }
            );
        });
    }
}
