using System.ComponentModel;
using System.Text.Json;
using FraudSentinel.AI.Core.Models;
using FraudSentinel.AI.Core.Services;
using FraudSentinel.AI.MCP.Commerce.Data;
using FraudSentinel.AI.MCP.Commerce.Models;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

namespace FraudSentinel.AI.MCP.Commerce.Tools;

[McpServerToolType]
public sealed class CommercePartnerTools(IDbContextFactory<FraudDbContext> dbFactory, IFraudDetectionService fraudDetectionService)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

    [McpServerTool]
    [Description("POC: Get order context from the partner data store. Replace/extend seeded data with real order-system integration.")]
    public async Task<object> GetOrderContext([Description("Order id")] string orderId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var row = await db.OrderContexts.AsNoTracking().FirstOrDefaultAsync(x => x.OrderId == orderId);
        if (row is null) return new { error = $"No order context found for orderId '{orderId}'." };

        return new { row.OrderId, row.UserId, row.Platform, row.OrderAmount, row.Currency, row.ItemCount, row.PaymentMethod, row.ShippingAddressIsNew, row.BillingShippingMismatch };
    }

    [McpServerTool]
    [Description("POC: Get customer order-history/risk snapshot from the partner data store.")]
    public async Task<object> GetCustomerOrderHistorySnapshot([Description("User id")] string userId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var row = await db.CustomerOrderSnapshots.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId);
        if (row is null) return new { error = $"No customer snapshot found for userId '{userId}'." };

        return new { row.UserId, row.AccountAgeDays, row.AverageOrderAmount, row.OrdersLast24Hours, row.TotalSpendLast24Hours, row.CancelledOrdersLast30Days, row.AddressChangedRecently };
    }

    [McpServerTool]
    [Description("Assess an e-commerce/quick-commerce order for suspicious/fraudulent activity. Input is a JSON object matching OrderActivityRequest. Returns explainable risk score and recommended action.")]
    public async Task<object> AssessOrderActivity([Description("JSON payload for OrderActivityRequest")] string requestJson)
    {
        var request = Deserialize<OrderActivityRequest>(requestJson);
        if (request is null) return InvalidPayload("OrderActivityRequest");
        if (string.IsNullOrWhiteSpace(request.UserId)) return new { error = "userId is required." };
        if (request.OrderAmount < 0) return new { error = "orderAmount cannot be negative." };

        var assessment = fraudDetectionService.AssessOrderActivity(request);
        await SaveAsync("commerce", request.UserId, assessment);
        return assessment;
    }

    [McpServerTool]
    [Description("List recent commerce/order fraud assessments recorded by this POC MCP server.")]
    public async Task<object> GetRecentFraudEvents([Description("Return only suspicious events. Default true.")] bool suspiciousOnly = true,
        [Description("Max items (1-100). Default 20.")] int take = 20)
    {
        take = Math.Clamp(take, 1, 100);
        await using var db = await dbFactory.CreateDbContextAsync();
        var q = db.FraudEvents.AsNoTracking().Where(x => x.Domain == "commerce");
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
