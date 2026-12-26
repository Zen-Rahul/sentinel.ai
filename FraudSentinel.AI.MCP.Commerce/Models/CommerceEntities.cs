namespace FraudSentinel.AI.MCP.Commerce.Models;

public sealed class OrderContextRecord
{
    public int Id { get; set; }
    public string OrderId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Platform { get; set; } = "marketplace";
    public decimal OrderAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public int ItemCount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public bool ShippingAddressIsNew { get; set; }
    public bool BillingShippingMismatch { get; set; }
}

public sealed class CustomerOrderSnapshot
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int AccountAgeDays { get; set; }
    public decimal AverageOrderAmount { get; set; }
    public int OrdersLast24Hours { get; set; }
    public decimal TotalSpendLast24Hours { get; set; }
    public int CancelledOrdersLast30Days { get; set; }
    public bool AddressChangedRecently { get; set; }
}
