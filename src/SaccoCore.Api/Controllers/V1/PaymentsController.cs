using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using SaccoCore.Application.Common.Interfaces;

namespace SaccoCore.Api.Controllers.V1;

/// <summary>
/// Shape of Safaricom's STK Push callback payload (Body.stkCallback...). CallbackMetadata is
/// only present when ResultCode is 0; on failure Safaricom omits it entirely.
/// </summary>
public record MpesaCallbackEnvelope(MpesaCallbackBody Body);

public record MpesaCallbackBody(MpesaStkCallback StkCallback);

public record MpesaStkCallback(
    string MerchantRequestID,
    string CheckoutRequestID,
    int ResultCode,
    string ResultDesc,
    MpesaCallbackMetadata? CallbackMetadata);

public record MpesaCallbackMetadata(IReadOnlyList<MpesaCallbackMetadataItem> Item);

public record MpesaCallbackMetadataItem(string Name, object? Value);

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class PaymentsController : ControllerBase
{
    private readonly IMpesaService _mpesaService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(IMpesaService mpesaService, ILogger<PaymentsController> logger)
    {
        _mpesaService = mpesaService;
        _logger = logger;
    }

    [HttpPost("mpesa/stk-push")]
    [ProducesResponseType(typeof(StkPushResult), StatusCodes.Status200OK)]
    public async Task<ActionResult<StkPushResult>> InitiateStkPush(StkPushRequest request, CancellationToken cancellationToken)
    {
        var result = await _mpesaService.InitiateStkPushAsync(request, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Safaricom calls this webhook asynchronously once the customer accepts or declines the STK
    /// prompt. It must always return the standard acknowledgement below, regardless of ResultCode,
    /// or Safaricom will retry the callback. Reconciling the outcome against a specific loan
    /// repayment or savings deposit (via CheckoutRequestID) is a follow-up step once payment
    /// attempts are tracked as their own aggregate.
    /// </summary>
    [HttpPost("mpesa/callback")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult MpesaCallback(MpesaCallbackEnvelope callback)
    {
        var stkCallback = callback.Body.StkCallback;

        _logger.LogInformation(
            "M-Pesa callback received for CheckoutRequestID {CheckoutRequestId}: ResultCode {ResultCode} ({ResultDesc})",
            stkCallback.CheckoutRequestID,
            stkCallback.ResultCode,
            stkCallback.ResultDesc);

        return Ok(new { ResultCode = 0, ResultDesc = "Success" });
    }
}
