namespace FraudSentinel.AI.Core.Models;

public enum RiskLevel
{
    Low,
    Medium,
    High,
    Critical
}

public enum RecommendedAction
{
    Allow,
    Challenge,
    Review,
    Block
}

public sealed class FraudSignal
{
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ScoreImpact { get; set; }
}

public sealed class FraudAssessment
{
    public bool IsSuspicious { get; set; }
    public int RiskScore { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public RecommendedAction RecommendedAction { get; set; }
    public string Summary { get; set; } = string.Empty;
    public List<FraudSignal> Signals { get; set; } = new();
    public DateTime AssessedAtUtc { get; set; } = DateTime.UtcNow;
    public string AssessmentId { get; set; } = Guid.NewGuid().ToString("N");
}

