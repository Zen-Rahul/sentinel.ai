using Microsoft.AspNetCore.Mvc;
using FraudSentinel.AI.Core.Models;
using FraudSentinel.AI.Core.Services;

namespace FraudSentinel.AI.API.Controllers;

[ApiController]
[Route("api/fraud")]
public sealed class FraudDetectionController : ControllerBase
{
    private readonly IFraudDetectionService _fraudDetectionService;

    public FraudDetectionController(IFraudDetectionService fraudDetectionService)
    {
        _fraudDetectionService = fraudDetectionService;
    }

    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Health()
    {
        return Ok(new
        {
            service = "FraudSentinel.AI",
            status = "Healthy",
            utc = DateTime.UtcNow
        });
    }

    [HttpPost("ott")]
    [ProducesResponseType(typeof(FraudAssessment), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<FraudAssessment> AssessOttActivity([FromBody] OttActivityRequest request)
    {
        var validation = ValidateOtt(request);
        if (validation is not null) return validation;

        var assessment = _fraudDetectionService.AssessOttActivity(request);
        return Ok(assessment);
    }

    [HttpPost("orders")]
    [ProducesResponseType(typeof(FraudAssessment), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<FraudAssessment> AssessOrderActivity([FromBody] OrderActivityRequest request)
    {
        var validation = ValidateOrder(request);
        if (validation is not null) return validation;

        var assessment = _fraudDetectionService.AssessOrderActivity(request);
        return Ok(assessment);
    }

    [HttpPost("bank-transactions")]
    [ProducesResponseType(typeof(FraudAssessment), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<FraudAssessment> AssessBankTransaction([FromBody] BankTransactionRequest request)
    {
        var validation = ValidateBank(request);
        if (validation is not null) return validation;

        var assessment = _fraudDetectionService.AssessBankTransaction(request);
        return Ok(assessment);
    }

    private ActionResult? ValidateOtt(OttActivityRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserId) && string.IsNullOrWhiteSpace(request.AccountId))
            return ValidationProblem("Either userId or accountId is required.");
        if (request.ConcurrentStreams < 0) return ValidationProblem("concurrentStreams cannot be negative.");
        if (request.MaxAllowedStreams < 0) return ValidationProblem("maxAllowedStreams cannot be negative.");
        if (request.FailedLoginAttemptsLastHour < 0) return ValidationProblem("failedLoginAttemptsLastHour cannot be negative.");
        return null;
    }

    private ActionResult? ValidateOrder(OrderActivityRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserId))
            return ValidationProblem("userId is required.");
        if (request.OrderAmount <= 0) return ValidationProblem("orderAmount must be greater than zero.");
        if (request.ItemCount < 0) return ValidationProblem("itemCount cannot be negative.");
        if (request.OrdersLast24Hours < 0) return ValidationProblem("ordersLast24Hours cannot be negative.");
        return null;
    }

    private ActionResult? ValidateBank(BankTransactionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.AccountId))
            return ValidationProblem("accountId is required.");
        if (request.Amount <= 0) return ValidationProblem("amount must be greater than zero.");
        if (request.TransactionsLast24Hours < 0) return ValidationProblem("transactionsLast24Hours cannot be negative.");
        return null;
    }

    private ActionResult ValidationProblem(string message)
    {
        return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
        {
            ["request"] = new[] { message }
        })
        {
            Title = "Invalid request",
            Status = StatusCodes.Status400BadRequest
        });
    }
}


