namespace FraudSentinel.AI.MCP.Ott.Models;

public sealed class OttAccountSnapshot
{
    public int Id { get; set; }
    public string AccountId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public int MaxAllowedStreams { get; set; }
    public int ActiveStreams { get; set; }
    public string KnownDevicesCsv { get; set; } = string.Empty;
    public string RecentCountriesCsv { get; set; } = string.Empty;
}

public sealed class OttLoginSignal
{
    public int Id { get; set; }
    public string AccountId { get; set; } = string.Empty;
    public int FailedLoginAttemptsLastHour { get; set; }
    public int DistinctCountriesLast24Hours { get; set; }
    public int DistinctIpsLast24Hours { get; set; }
    public string LastLoginCountry { get; set; } = string.Empty;
    public string PreviousCountry { get; set; } = string.Empty;
    public bool LocationChangedRapidly { get; set; }
    public bool IsNewDevice { get; set; }
    public DateTime LastSeenUtc { get; set; }
}
