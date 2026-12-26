using FraudSentinel.AI.Core.Models;

namespace FraudSentinel.AI.Core.Services;

public sealed class FraudDetectionService : IFraudDetectionService
{
    public FraudAssessment AssessOttActivity(OttActivityRequest request)
    {
        var signals = new List<FraudSignal>();

        if (request.MaxAllowedStreams > 0 && request.ConcurrentStreams > request.MaxAllowedStreams)
        {
            var over = request.ConcurrentStreams - request.MaxAllowedStreams;
            signals.Add(new FraudSignal
            {
                Code = "OTT_CONCURRENT_STREAMS_EXCEEDED",
                Description = $"Concurrent streams ({request.ConcurrentStreams}) exceed plan limit ({request.MaxAllowedStreams}).",
                ScoreImpact = Math.Min(45, 20 + (over * 10))
            });
        }

        if (request.IsNewDevice)
        {
            signals.Add(new FraudSignal
            {
                Code = "OTT_NEW_DEVICE",
                Description = "Login/activity from a new device.",
                ScoreImpact = 10
            });
        }

        if (request.FailedLoginAttemptsLastHour >= 5)
        {
            signals.Add(new FraudSignal
            {
                Code = "OTT_BRUTE_FORCE_PATTERN",
                Description = $"High failed login attempts in the last hour ({request.FailedLoginAttemptsLastHour}).",
                ScoreImpact = 30
            });
        }
        else if (request.FailedLoginAttemptsLastHour >= 3)
        {
            signals.Add(new FraudSignal
            {
                Code = "OTT_MULTIPLE_FAILED_LOGINS",
                Description = $"Multiple failed login attempts in the last hour ({request.FailedLoginAttemptsLastHour}).",
                ScoreImpact = 15
            });
        }

        if (request.DistinctCountriesLast24Hours >= 3)
        {
            signals.Add(new FraudSignal
            {
                Code = "OTT_MULTI_COUNTRY_ACCESS",
                Description = $"Account accessed from {request.DistinctCountriesLast24Hours} countries in 24 hours (possible credential sharing).",
                ScoreImpact = 35
            });
        }
        else if (request.DistinctCountriesLast24Hours == 2)
        {
            signals.Add(new FraudSignal
            {
                Code = "OTT_GEO_ANOMALY",
                Description = "Account accessed from 2 countries in 24 hours.",
                ScoreImpact = 15
            });
        }

        if (request.DistinctIpsLast24Hours >= 8)
        {
            signals.Add(new FraudSignal
            {
                Code = "OTT_MANY_IPS",
                Description = $"Account accessed from {request.DistinctIpsLast24Hours} distinct IPs in 24 hours.",
                ScoreImpact = 20
            });
        }

        if (request.LocationChangedRapidly && !IsSameCountry(request.PreviousCountry, request.Country))
        {
            signals.Add(new FraudSignal
            {
                Code = "OTT_IMPOSSIBLE_TRAVEL",
                Description = $"Rapid location change detected{FormatCountryPair(request.PreviousCountry, request.Country)}.",
                ScoreImpact = 30
            });
        }

        if (request.IsVpnOrProxySuspected)
        {
            signals.Add(new FraudSignal
            {
                Code = "OTT_VPN_PROXY",
                Description = "VPN/proxy usage suspected for the session.",
                ScoreImpact = 10
            });
        }

        if (request.WatchMinutesLastHour > 60)
        {
            signals.Add(new FraudSignal
            {
                Code = "OTT_ABNORMAL_USAGE",
                Description = $"Abnormal watch volume in the last hour ({request.WatchMinutesLastHour} minutes).",
                ScoreImpact = 10
            });
        }

        if (request.PasswordChangedRecently && request.IsNewDevice)
        {
            signals.Add(new FraudSignal
            {
                Code = "OTT_PASSWORD_CHANGE_NEW_DEVICE",
                Description = "Password changed recently and activity is from a new device.",
                ScoreImpact = 15
            });
        }

        return BuildAssessment(signals, "OTT activity");
    }

    public FraudAssessment AssessOrderActivity(OrderActivityRequest request)
    {
        var signals = new List<FraudSignal>();
        var amount = Math.Max(0, request.OrderAmount);
        var avg = Math.Max(0, request.AverageOrderAmount);

        if (avg > 0 && amount >= avg * 5 && amount >= 100)
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_AMOUNT_SPIKE",
                Description = $"Order amount ({amount:0.##} {request.Currency}) is far above user average ({avg:0.##} {request.Currency}).",
                ScoreImpact = 25
            });
        }

        if (amount >= 1000)
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_HIGH_VALUE",
                Description = $"High-value order ({amount:0.##} {request.Currency}).",
                ScoreImpact = 15
            });
        }

        if (request.OrdersLast24Hours >= 10)
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_VELOCITY_HIGH",
                Description = $"Unusually high order velocity ({request.OrdersLast24Hours} orders in 24 hours).",
                ScoreImpact = 30
            });
        }
        else if (request.OrdersLast24Hours >= 5)
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_VELOCITY_ELEVATED",
                Description = $"Elevated order velocity ({request.OrdersLast24Hours} orders in 24 hours).",
                ScoreImpact = 15
            });
        }

        if (request.AccountAgeDays >= 0 && request.AccountAgeDays < 7 && amount >= 200)
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_NEW_ACCOUNT_HIGH_VALUE",
                Description = $"New account ({request.AccountAgeDays} days old) placing a high-value order.",
                ScoreImpact = 25
            });
        }

        if (request.IsNewDevice)
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_NEW_DEVICE",
                Description = "Order placed from a new device.",
                ScoreImpact = 10
            });
        }

        if (request.ShippingAddressIsNew)
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_NEW_SHIPPING_ADDRESS",
                Description = "Order uses a new shipping address.",
                ScoreImpact = 10
            });
        }

        if (request.BillingShippingMismatch)
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_ADDRESS_MISMATCH",
                Description = "Billing and shipping addresses do not match.",
                ScoreImpact = 15
            });
        }

        if (request.AddressChangedRecently && amount >= 200)
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_RECENT_ADDRESS_CHANGE",
                Description = "Address was changed recently before a high-value order.",
                ScoreImpact = 15
            });
        }

        if (request.QuantityPerSingleItem >= 10)
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_ITEM_QUANTITY_ANOMALY",
                Description = $"Unusual quantity for a single item ({request.QuantityPerSingleItem}).",
                ScoreImpact = 20
            });
        }

        if (request.CancelledOrdersLast30Days >= 5)
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_CANCEL_HISTORY",
                Description = $"High number of cancelled orders in last 30 days ({request.CancelledOrdersLast30Days}).",
                ScoreImpact = 10
            });
        }

        if (IsUnusualHour(request.OrderTimeUtc))
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_UNUSUAL_HOUR",
                Description = $"Order placed at an unusual hour ({request.OrderTimeUtc:HH:mm} UTC).",
                ScoreImpact = 5
            });
        }

        if (request.IsNewDevice && amount >= 300 && request.ShippingAddressIsNew)
        {
            signals.Add(new FraudSignal
            {
                Code = "ORDER_TRIANGULATION_PATTERN",
                Description = "New device + new shipping address + high-value order combination detected.",
                ScoreImpact = 20
            });
        }

        return BuildAssessment(signals, "order activity");
    }

    public FraudAssessment AssessBankTransaction(BankTransactionRequest request)
    {
        var signals = new List<FraudSignal>();
        var amount = Math.Max(0, request.Amount);
        var avg = Math.Max(0, request.AverageTransactionAmount);
        var isOutgoing = IsOutgoingTransaction(request.TransactionType);

        if (avg > 0 && amount >= avg * 6 && amount >= 200)
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_AMOUNT_SPIKE",
                Description = $"Transaction amount ({amount:0.##} {request.Currency}) is far above account average ({avg:0.##} {request.Currency}).",
                ScoreImpact = 30
            });
        }

        if (request.DailyLimit > 0 && request.TotalAmountLast24Hours + amount > request.DailyLimit)
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_DAILY_LIMIT_BREACH",
                Description = $"Transaction would breach daily limit ({request.DailyLimit:0.##} {request.Currency}).",
                ScoreImpact = 25
            });
        }

        if (request.TransactionsLast24Hours >= 15)
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_VELOCITY_HIGH",
                Description = $"High transaction velocity ({request.TransactionsLast24Hours} transactions in 24 hours).",
                ScoreImpact = 25
            });
        }
        else if (request.TransactionsLast24Hours >= 8)
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_VELOCITY_ELEVATED",
                Description = $"Elevated transaction velocity ({request.TransactionsLast24Hours} transactions in 24 hours).",
                ScoreImpact = 10
            });
        }

        if (request.IsInternational)
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_INTERNATIONAL",
                Description = "International transaction detected.",
                ScoreImpact = 10
            });
        }

        if (request.LocationChangedRapidly && !IsSameCountry(request.PreviousCountry, request.Country))
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_IMPOSSIBLE_TRAVEL",
                Description = $"Rapid location change detected{FormatCountryPair(request.PreviousCountry, request.Country)}.",
                ScoreImpact = 30
            });
        }

        if (request.IsNewDevice || request.IsFirstTransactionOnDevice)
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_NEW_DEVICE",
                Description = "Transaction from a new or first-seen device.",
                ScoreImpact = 10
            });
        }

        if (request.BeneficiaryIsNew && isOutgoing && amount >= 500)
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_NEW_BENEFICIARY_HIGH_VALUE",
                Description = "High-value outgoing transfer to a new beneficiary.",
                ScoreImpact = 25
            });
        }

        if (request.FailedPinAttemptsLastHour >= 3)
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_PIN_FAILURES",
                Description = $"Multiple failed PIN/OTP attempts in the last hour ({request.FailedPinAttemptsLastHour}).",
                ScoreImpact = 25
            });
        }

        if (request.CardPresent == false && string.Equals(request.Channel, "atm", StringComparison.OrdinalIgnoreCase))
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_CARD_NOT_PRESENT_ATM",
                Description = "ATM transaction flagged as card-not-present (anomalous).",
                ScoreImpact = 30
            });
        }

        if (IsUnusualHour(request.TransactionTimeUtc) && amount >= 300)
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_UNUSUAL_HOUR",
                Description = $"High-value transaction at an unusual hour ({request.TransactionTimeUtc:HH:mm} UTC).",
                ScoreImpact = 10
            });
        }

        if (request.AccountAgeDays >= 0 && request.AccountAgeDays < 30 && amount >= 1000)
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_NEW_ACCOUNT_HIGH_VALUE",
                Description = $"New account ({request.AccountAgeDays} days old) performing a high-value transaction.",
                ScoreImpact = 20
            });
        }

        if (request.IsInternational && (request.IsNewDevice || request.IsFirstTransactionOnDevice) && amount >= 500)
        {
            signals.Add(new FraudSignal
            {
                Code = "BANK_INTERNATIONAL_NEW_DEVICE_HIGH_VALUE",
                Description = "International high-value transaction from a new/first-seen device.",
                ScoreImpact = 20
            });
        }

        return BuildAssessment(signals, "bank transaction");
    }

    private static FraudAssessment BuildAssessment(List<FraudSignal> signals, string domain)
    {
        var score = Math.Clamp(signals.Sum(s => s.ScoreImpact), 0, 100);
        var level = score switch
        {
            >= 80 => RiskLevel.Critical,
            >= 60 => RiskLevel.High,
            >= 30 => RiskLevel.Medium,
            _ => RiskLevel.Low
        };

        var action = level switch
        {
            RiskLevel.Critical => RecommendedAction.Block,
            RiskLevel.High => RecommendedAction.Review,
            RiskLevel.Medium => RecommendedAction.Challenge,
            _ => RecommendedAction.Allow
        };

        // Escalate to block for explicit high-confidence compromise patterns.
        if (signals.Any(s => s.Code is "OTT_BRUTE_FORCE_PATTERN" or "BANK_PIN_FAILURES") && score >= 60)
        {
            action = RecommendedAction.Block;
        }

        var isSuspicious = score >= 30;
        var summary = isSuspicious
            ? $"Suspicious {domain} detected. Risk {level} ({score}/100) with {signals.Count} signal(s). Recommended action: {action}."
            : $"No strong fraud signals detected for {domain}. Risk {level} ({score}/100). Recommended action: {action}.";

        return new FraudAssessment
        {
            IsSuspicious = isSuspicious,
            RiskScore = score,
            RiskLevel = level,
            RecommendedAction = action,
            Summary = summary,
            Signals = signals.OrderByDescending(s => s.ScoreImpact).ToList(),
            AssessedAtUtc = DateTime.UtcNow
        };
    }

    private static bool IsUnusualHour(DateTime utc)
    {
        var hour = utc.Hour;
        return hour >= 0 && hour <= 4;
    }

    private static bool IsSameCountry(string? a, string? b)
    {
        return !string.IsNullOrWhiteSpace(a)
            && !string.IsNullOrWhiteSpace(b)
            && string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsOutgoingTransaction(string? transactionType)
    {
        if (string.IsNullOrWhiteSpace(transactionType))
        {
            return true; // safer default for risk scoring when type is unknown
        }

        return transactionType.Trim().ToLowerInvariant() is "debit" or "transfer" or "withdrawal" or "payment" or "wire";
    }

    private static string FormatCountryPair(string? previous, string? current)
    {
        if (string.IsNullOrWhiteSpace(previous) && string.IsNullOrWhiteSpace(current))
            return string.Empty;
        if (string.IsNullOrWhiteSpace(previous))
            return $" (to {current})";
        if (string.IsNullOrWhiteSpace(current))
            return $" (from {previous})";
        return $" ({previous} -> {current})";
    }
}
