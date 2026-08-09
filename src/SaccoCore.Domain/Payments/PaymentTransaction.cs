using SaccoCore.Domain.Common;
using SaccoCore.Domain.Exceptions;

namespace SaccoCore.Domain.Payments;

public enum PaymentStatus
{
    Pending,
    Completed,
    Failed,
    Reversed,
}

public enum PaymentPurpose
{
    LoanRepayment,
    SavingsDeposit,
    ShareContribution,
}

public class PaymentTransaction : AuditableEntity, IAggregateRoot
{
    public Guid MemberId { get; private set; }
    public PaymentChannel Channel { get; private set; }
    public PaymentPurpose Purpose { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string? ExternalReference { get; private set; }

    private PaymentTransaction()
    {
    }

    private PaymentTransaction(Guid memberId, PaymentChannel channel, PaymentPurpose purpose, decimal amount)
    {
        MemberId = memberId;
        Channel = channel;
        Purpose = purpose;
        Amount = amount;
        Status = PaymentStatus.Pending;
    }

    public static PaymentTransaction Initiate(Guid memberId, PaymentChannel channel, PaymentPurpose purpose, decimal amount)
    {
        Guard.AgainstNegativeOrZero(amount, nameof(amount));
        return new PaymentTransaction(memberId, channel, purpose, amount);
    }

    public void MarkCompleted(string externalReference)
    {
        Guard.AgainstNullOrWhiteSpace(externalReference, nameof(externalReference));

        if (Status != PaymentStatus.Pending)
        {
            throw new DomainException($"Cannot complete a payment in {Status} status.");
        }

        Status = PaymentStatus.Completed;
        ExternalReference = externalReference.Trim();
    }

    public void MarkFailed()
    {
        if (Status != PaymentStatus.Pending)
        {
            throw new DomainException($"Cannot fail a payment in {Status} status.");
        }

        Status = PaymentStatus.Failed;
    }

    public void Reverse()
    {
        if (Status != PaymentStatus.Completed)
        {
            throw new DomainException($"Only completed payments can be reversed. Current status: {Status}.");
        }

        Status = PaymentStatus.Reversed;
    }
}
