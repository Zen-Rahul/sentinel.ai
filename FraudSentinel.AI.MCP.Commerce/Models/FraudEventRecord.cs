namespace FraudSentinel.AI.MCP.Commerce.Models;

public sealed class FraudEventRecord
{
    public int Id { get; set; }
    public string AssessmentId { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public bool IsSuspicious { get; set; }
    public int RiskScore { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public string RecommendedAction { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string SignalsJson { get; set; } = "[]";
    public DateTime AssessedAtUtc { get; set; }
}

