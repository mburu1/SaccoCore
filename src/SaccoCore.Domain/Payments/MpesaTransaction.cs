using SaccoCore.Domain.Common;
using SaccoCore.Domain.Exceptions;

namespace SaccoCore.Domain.Payments;

public class MpesaTransaction : BaseEntity
{
    public Guid PaymentTransactionId { get; private set; }
    public PaymentTransaction? PaymentTransaction { get; private set; }
    public string MerchantRequestId { get; private set; }
    public string CheckoutRequestId { get; private set; }
    public string? MpesaReceiptNumber { get; private set; }
    public string PhoneNumber { get; private set; }
    public int ResultCode { get; private set; }
    public string? ResultDescription { get; private set; }
    public DateTime? CallbackReceivedAtUtc { get; private set; }

    public bool IsSuccessful => ResultCode == 0;

    private MpesaTransaction()
    {
        MerchantRequestId = null!;
        CheckoutRequestId = null!;
        PhoneNumber = null!;
    }

    private MpesaTransaction(Guid paymentTransactionId, string merchantRequestId, string checkoutRequestId, string phoneNumber)
    {
        PaymentTransactionId = paymentTransactionId;
        MerchantRequestId = merchantRequestId;
        CheckoutRequestId = checkoutRequestId;
        PhoneNumber = phoneNumber;
    }

    public static MpesaTransaction Record(Guid paymentTransactionId, string merchantRequestId, string checkoutRequestId, string phoneNumber)
    {
        Guard.AgainstNullOrWhiteSpace(merchantRequestId, nameof(merchantRequestId));
        Guard.AgainstNullOrWhiteSpace(checkoutRequestId, nameof(checkoutRequestId));
        Guard.AgainstNullOrWhiteSpace(phoneNumber, nameof(phoneNumber));

        return new MpesaTransaction(paymentTransactionId, merchantRequestId.Trim(), checkoutRequestId.Trim(), phoneNumber.Trim());
    }

    public void ApplyCallback(int resultCode, string? resultDescription, string? mpesaReceiptNumber, DateTime callbackReceivedAtUtc)
    {
        if (CallbackReceivedAtUtc is not null)
        {
            throw new DomainException("A callback has already been recorded for this M-Pesa transaction.");
        }

        ResultCode = resultCode;
        ResultDescription = resultDescription;
        MpesaReceiptNumber = mpesaReceiptNumber;
        CallbackReceivedAtUtc = callbackReceivedAtUtc;
    }
}
