namespace SaccoCore.Mobile.Models;

/// <summary>
/// Mirrors SaccoCore.Api.Controllers.V1.PostRepaymentRequest. Channel is a plain string here
/// (always "MpesaDaraja" from this app) rather than a full enum mirror, since the Api serializes
/// PaymentChannel as its member name and this is the only channel the mobile app ever sends.
/// </summary>
public class PostRepaymentRequest
{
    public decimal Amount { get; set; }
    public string Channel { get; set; } = "MpesaDaraja";
    public string? Reference { get; set; }
}
