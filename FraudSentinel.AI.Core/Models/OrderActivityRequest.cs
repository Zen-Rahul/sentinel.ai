namespace FraudSentinel.AI.Core.Models;

public sealed class OrderActivityRequest
{
    public string UserId { get; set; } = string.Empty;
    public string? OrderId { get; set; }
    public string Platform { get; set; } = "generic"; // zomato, amazon, etc.
    public decimal OrderAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public int ItemCount { get; set; }
    public string? Category { get; set; }
    public string? PaymentMethod { get; set; } // card, cod, wallet, upi
    public string? IpAddress { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? DeviceId { get; set; }
    public bool IsNewDevice { get; set; }
    public DateTime OrderTimeUtc { get; set; } = DateTime.UtcNow;

    public int OrdersLast24Hours { get; set; }
    public decimal TotalSpendLast24Hours { get; set; }
    public decimal AverageOrderAmount { get; set; }
    public int AccountAgeDays { get; set; }
    public bool ShippingAddressIsNew { get; set; }
    public bool BillingShippingMismatch { get; set; }
    public bool PromoCodeUsed { get; set; }
    public int QuantityPerSingleItem { get; set; }
    public bool IsHighValueCategory { get; set; }
    public int CancelledOrdersLast30Days { get; set; }
    public bool AddressChangedRecently { get; set; }
}

