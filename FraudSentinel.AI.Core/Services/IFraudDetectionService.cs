using FraudSentinel.AI.Core.Models;

namespace FraudSentinel.AI.Core.Services;

public interface IFraudDetectionService
{
    FraudAssessment AssessOttActivity(OttActivityRequest request);
    FraudAssessment AssessOrderActivity(OrderActivityRequest request);
    FraudAssessment AssessBankTransaction(BankTransactionRequest request);
}

