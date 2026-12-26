namespace FraudSentinel.AI.Core.Models;

public sealed class OttActivityRequest
{
    public string UserId { get; set; } = string.Empty;
    public string AccountId { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? DeviceId { get; set; }
    public string? DeviceType { get; set; } // tv, mobile, web, tablet
    public DateTime EventTimeUtc { get; set; } = DateTime.UtcNow;

    public int ConcurrentStreams { get; set; }
    public int MaxAllowedStreams { get; set; } = 2;
    public bool IsNewDevice { get; set; }
    public int FailedLoginAttemptsLastHour { get; set; }
    public int DistinctCountriesLast24Hours { get; set; }
    public int DistinctIpsLast24Hours { get; set; }
    public int WatchMinutesLastHour { get; set; }
    public bool LocationChangedRapidly { get; set; }
    public string? PreviousCountry { get; set; }
    public bool IsVpnOrProxySuspected { get; set; }
    public bool PasswordChangedRecently { get; set; }
}

