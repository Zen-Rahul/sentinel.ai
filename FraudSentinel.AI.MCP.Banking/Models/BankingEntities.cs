namespace FraudSentinel.AI.MCP.Banking.Models;

public sealed class TransactionContextRecord
{
    public int Id { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string AccountId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string TransactionType { get; set; } = string.Empty;
    public string Channel { get; set; } = string.Empty;
    public bool IsInternational { get; set; }
    public bool BeneficiaryIsNew { get; set; }
}

public sealed class AccountRiskSnapshot
{
    public int Id { get; set; }
    public string AccountId { get; set; } = string.Empty;
    public int AccountAgeDays { get; set; }
    public decimal AverageTransactionAmount { get; set; }
    public int TransactionsLast24Hours { get; set; }
    public decimal TotalAmountLast24Hours { get; set; }
    public decimal DailyLimit { get; set; }
    public int FailedPinAttemptsLastHour { get; set; }
    public bool IsNewDevice { get; set; }
    public bool LocationChangedRapidly { get; set; }
    public string PreviousCountry { get; set; } = string.Empty;
    public string CurrentCountry { get; set; } = string.Empty;
}
