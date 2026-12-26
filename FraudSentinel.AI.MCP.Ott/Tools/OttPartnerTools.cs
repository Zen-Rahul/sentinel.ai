using System.ComponentModel;
using System.Text.Json;
using FraudSentinel.AI.Core.Models;
using FraudSentinel.AI.Core.Services;
using FraudSentinel.AI.MCP.Ott.Data;
using FraudSentinel.AI.MCP.Ott.Models;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

namespace FraudSentinel.AI.MCP.Ott.Tools;

[McpServerToolType]
public sealed class OttPartnerTools(IDbContextFactory<FraudDbContext> dbFactory, IFraudDetectionService fraudDetectionService)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

    [McpServerTool]
    [Description("POC: Get an OTT account streaming snapshot (plan limits, active streams, known devices) from the partner data store. Replace/extend the seeded data with real integration.")]
    public async Task<object> GetAccountStreamSnapshot([Description("Partner account/member id")] string accountId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var row = await db.OttAccountSnapshots.AsNoTracking().FirstOrDefaultAsync(x => x.AccountId == accountId);
        if (row is null) return new { error = $"No account snapshot found for accountId '{accountId}'." };

        return new
        {
            row.AccountId,
            row.UserId,
            row.Plan,
            row.MaxAllowedStreams,
            row.ActiveStreams,
            knownDevices = SplitCsv(row.KnownDevicesCsv),
            recentCountries = SplitCsv(row.RecentCountriesCsv)
        };
    }

    [McpServerTool]
    [Description("POC: Get recent login/session signals for an OTT account from the partner data store.")]
    public async Task<object> GetRecentLoginSignals([Description("Partner account/member id")] string accountId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var row = await db.OttLoginSignals.AsNoTracking().FirstOrDefaultAsync(x => x.AccountId == accountId);
        if (row is null) return new { error = $"No login signals found for accountId '{accountId}'." };

        return new
        {
            row.AccountId,
            row.FailedLoginAttemptsLastHour,
            row.DistinctCountriesLast24Hours,
            row.DistinctIpsLast24Hours,
            lastLoginCountry = row.LastLoginCountry,
            previousCountry = row.PreviousCountry,
            row.LocationChangedRapidly,
            row.IsNewDevice,
            row.LastSeenUtc
        };
    }

    [McpServerTool]
    [Description("Assess OTT/streaming activity for suspicious behavior (credential sharing, account takeover, stream abuse). Input is a JSON object matching OttActivityRequest. Returns explainable risk score and recommended action.")]
    public async Task<object> AssessOttActivity([Description("JSON payload for OttActivityRequest")] string requestJson)
    {
        var request = Deserialize<OttActivityRequest>(requestJson);
        if (request is null) return InvalidPayload("OttActivityRequest");
        if (string.IsNullOrWhiteSpace(request.UserId) && string.IsNullOrWhiteSpace(request.AccountId))
            return new { error = "Either userId or accountId is required." };

        var assessment = fraudDetectionService.AssessOttActivity(request);
        await SaveAsync("ott", request.AccountId ?? request.UserId ?? string.Empty, assessment);
        return assessment;
    }

    [McpServerTool]
    [Description("List recent OTT fraud assessments recorded by this POC MCP server.")]
    public async Task<object> GetRecentFraudEvents([Description("Return only suspicious events. Default true.")] bool suspiciousOnly = true,
        [Description("Max items (1-100). Default 20.")] int take = 20)
    {
        take = Math.Clamp(take, 1, 100);
        await using var db = await dbFactory.CreateDbContextAsync();
        var q = db.FraudEvents.AsNoTracking().Where(x => x.Domain == "ott");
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

    private static string[] SplitCsv(string? value) =>
        string.IsNullOrWhiteSpace(value) ? Array.Empty<string>() : value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static T? Deserialize<T>(string json) { try { return JsonSerializer.Deserialize<T>(json, JsonOptions); } catch { return default; } }
    private static object InvalidPayload(string expected) => new { error = $"Invalid JSON payload. Expected a JSON object matching {expected}." };
}
