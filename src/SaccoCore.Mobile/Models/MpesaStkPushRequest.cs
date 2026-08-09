namespace SaccoCore.Mobile.Models;

// Mirrors SaccoCore.Application.Common.Interfaces.StkPushRequest.
public class MpesaStkPushRequest
{
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string AccountReference { get; set; } = string.Empty;
    public string TransactionDescription { get; set; } = string.Empty;
}
