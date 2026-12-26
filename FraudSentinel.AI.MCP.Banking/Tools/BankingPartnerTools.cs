using System.ComponentModel;
using System.Text.Json;
using FraudSentinel.AI.Core.Models;
using FraudSentinel.AI.Core.Services;
using FraudSentinel.AI.MCP.Banking.Data;
using FraudSentinel.AI.MCP.Banking.Models;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

namespace FraudSentinel.AI.MCP.Banking.Tools;

[McpServerToolType]
public sealed class BankingPartnerTools(IDbContextFactory<FraudDbContext> dbFactory, IFraudDetectionService fraudDetectionService)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

    [McpServerTool]
    [Description("POC: Get bank transaction context from the partner data store. Replace/extend seeded data with real core-banking integration.")]
    public async Task<object> GetTransactionContext([Description("Transaction id")] string transactionId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var row = await db.TransactionContexts.AsNoTracking().FirstOrDefaultAsync(x => x.TransactionId == transactionId);
        if (row is null) return new { error = $"No transaction context found for transactionId '{transactionId}'." };

        return new { row.TransactionId, row.AccountId, row.Amount, row.Currency, row.TransactionType, row.Channel, row.IsInternational, row.BeneficiaryIsNew };
    }

    [McpServerTool]
    [Description("POC: Get account risk snapshot (history/limits/device signals) from the partner data store.")]
    public async Task<object> GetAccountRiskSnapshot([Description("Account id")] string accountId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var row = await db.AccountRiskSnapshots.AsNoTracking().FirstOrDefaultAsync(x => x.AccountId == accountId);
        if (row is null) return new { error = $"No account risk snapshot found for accountId '{accountId}'." };

        return new { row.AccountId, row.AccountAgeDays, row.AverageTransactionAmount, row.TransactionsLast24Hours, row.TotalAmountLast24Hours, row.DailyLimit, row.FailedPinAttemptsLastHour, row.IsNewDevice, row.LocationChangedRapidly, row.PreviousCountry, currentCountry = row.CurrentCountry };
    }

    [McpServerTool]
    [Description("Assess a bank transaction for suspicious/fraudulent activity. Input is a JSON object matching BankTransactionRequest. Returns explainable risk score and recommended action.")]
    public async Task<object> AssessBankTransaction([Description("JSON payload for BankTransactionRequest")] string requestJson)
    {
        var request = Deserialize<BankTransactionRequest>(requestJson);
        if (request is null) return InvalidPayload("BankTransactionRequest");
        if (string.IsNullOrWhiteSpace(request.AccountId)) return new { error = "accountId is required." };
        if (request.Amount <= 0) return new { error = "amount must be greater than zero." };

        var assessment = fraudDetectionService.AssessBankTransaction(request);
        await SaveAsync("banking", request.AccountId, assessment);
        return assessment;
    }

    [McpServerTool]
    [Description("List recent banking fraud assessments recorded by this POC MCP server.")]
    public async Task<object> GetRecentFraudEvents([Description("Return only suspicious events. Default true.")] bool suspiciousOnly = true,
        [Description("Max items (1-100). Default 20.")] int take = 20)
    {
        take = Math.Clamp(take, 1, 100);
        await using var db = await dbFactory.CreateDbContextAsync();
        var q = db.FraudEvents.AsNoTracking().Where(x => x.Domain == "banking");
        if (suspiciousOnly) q = q.Where(x => x.IsSuspicious);
        var items = await q.OrderByDescending(x => x.AssessedAtUtc).Take(take)
            .Select(x => new { x.Id, x.AssessmentId, x.Domain, x.SubjectId, x.IsSuspicious, x.RiskScore, x.RiskLevel, x.RecommendedAction, x.Summary, x.AssessedAtUtc })
            .ToListAsync();
        return new { count = items.Count, items };
    }

    private async Task SaveAsync(string domain, string subjectId, FraudAssessment assessment)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.FraudEvents.Add(new FraudEventRecord
        {
            AssessmentId = assessment.AssessmentId, Domain = domain, SubjectId = subjectId,
            IsSuspicious = assessment.IsSuspicious, RiskScore = assessment.RiskScore,
            RiskLevel = assessment.RiskLevel.ToString(), RecommendedAction = assessment.RecommendedAction.ToString(),
            Summary = assessment.Summary, SignalsJson = JsonSerializer.Serialize(assessment.Signals, JsonOptions), AssessedAtUtc = assessment.AssessedAtUtc
        });
        await db.SaveChangesAsync();
    }

    private static T? Deserialize<T>(string json) { try { return JsonSerializer.Deserialize<T>(json, JsonOptions); } catch { return default; } }
    private static object InvalidPayload(string expected) => new { error = $"Invalid JSON payload. Expected a JSON object matching {expected}." };
}
