namespace SaccoCore.Mobile.Models;

// Mirrors SaccoCore.Application.Common.Interfaces.StkPushResult. A successful result only means
// the payment prompt reached the customer's phone - it does not mean the payment has completed.
public class StkPushResult
{
    public bool Success { get; set; }
    public string? MerchantRequestId { get; set; }
    public string? CheckoutRequestId { get; set; }
    public string? ErrorMessage { get; set; }
}
