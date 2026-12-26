namespace FraudSentinel.AI.Core.Models;

public sealed class BankTransactionRequest
{
    public string AccountId { get; set; } = string.Empty;
    public string? TransactionId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string TransactionType { get; set; } = "debit"; // debit, credit, transfer
    public string Channel { get; set; } = "online"; // atm, pos, online, wire, mobile
    public string? MerchantCategory { get; set; }
    public string? IpAddress { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? DeviceId { get; set; }
    public bool IsNewDevice { get; set; }
    public DateTime TransactionTimeUtc { get; set; } = DateTime.UtcNow;

    public int TransactionsLast24Hours { get; set; }
    public decimal TotalAmountLast24Hours { get; set; }
    public decimal AverageTransactionAmount { get; set; }
    public int AccountAgeDays { get; set; }
    public bool IsInternational { get; set; }
    public bool BeneficiaryIsNew { get; set; }
    public int FailedPinAttemptsLastHour { get; set; }
    public bool? CardPresent { get; set; } // null = unknown
    public bool LocationChangedRapidly { get; set; }
    public string? PreviousCountry { get; set; }
    public bool IsFirstTransactionOnDevice { get; set; }
    public decimal DailyLimit { get; set; }
}


