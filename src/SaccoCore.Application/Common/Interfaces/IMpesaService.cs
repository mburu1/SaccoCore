namespace SaccoCore.Application.Common.Interfaces;

public record StkPushRequest(string PhoneNumber, decimal Amount, string AccountReference, string TransactionDescription);

public record StkPushResult(bool Success, string? MerchantRequestId, string? CheckoutRequestId, string? ErrorMessage);

public interface IMpesaService
{
    Task<StkPushResult> InitiateStkPushAsync(StkPushRequest request, CancellationToken cancellationToken);
}
