using SaccoCore.Domain.Common;
using SaccoCore.Domain.Exceptions;
using SaccoCore.Domain.Guarantors;
using SaccoCore.Domain.Loans.Amortization;
using SaccoCore.Domain.Members;
using SaccoCore.Domain.Payments;
using SaccoCore.Domain.Products;

namespace SaccoCore.Domain.Loans;

public class Loan : AuditableEntity, IAggregateRoot
{
    private readonly List<LoanApproval> _approvals = [];
    private readonly List<Guarantor> _guarantors = [];
    private readonly List<AmortizationScheduleEntry> _amortizationSchedule = [];
    private readonly List<RepaymentTransaction> _repayments = [];
    private readonly List<PenaltyCharge> _penaltyCharges = [];

    public string LoanNumber { get; private set; }
    public Guid MemberId { get; private set; }
    public Member? Member { get; private set; }
    public Guid LoanProductId { get; private set; }
    public LoanProduct? LoanProduct { get; private set; }
    public decimal PrincipalAmount { get; private set; }
    public decimal InterestRate { get; private set; }
    public InterestCalculationMethod InterestMethod { get; private set; }
    public int TermMonths { get; private set; }
    public int MinGuarantorsRequired { get; private set; }
    public LoanStatus Status { get; private set; }
    public string SubmittedByUserId { get; private set; }
    public DateOnly? DisbursementDate { get; private set; }
    public DateOnly? MaturityDate { get; private set; }

    // All five collections below are owned children of the Loan aggregate (their LoanId FK has
    // no meaning without this Loan), so they are always loaded and mutated together with it -
    // unlike Member/LoanProduct, which are separate aggregate roots reached only by FK.
    public IReadOnlyCollection<LoanApproval> Approvals => _approvals.AsReadOnly();
    public IReadOnlyCollection<Guarantor> Guarantors => _guarantors.AsReadOnly();
    public IReadOnlyCollection<AmortizationScheduleEntry> AmortizationSchedule => _amortizationSchedule.AsReadOnly();
    public IReadOnlyCollection<RepaymentTransaction> Repayments => _repayments.AsReadOnly();
    public IReadOnlyCollection<PenaltyCharge> PenaltyCharges => _penaltyCharges.AsReadOnly();

    public decimal OutstandingPrincipal => _amortizationSchedule.Sum(e => e.PrincipalDue - e.PrincipalPaid);
    public decimal OutstandingInterest => _amortizationSchedule.Sum(e => e.InterestDue - e.InterestPaid);
    public decimal OutstandingPenalties => _penaltyCharges.Sum(p => p.OutstandingAmount);
    public decimal OutstandingBalance => OutstandingPrincipal + OutstandingInterest + OutstandingPenalties;
    public bool IsFullyGuaranteed => _guarantors.Count(g => g.Status == GuarantorStatus.Active) >= MinGuarantorsRequired;

    private Loan()
    {
        LoanNumber = null!;
        SubmittedByUserId = null!;
    }

    private Loan(
        string loanNumber,
        Guid memberId,
        Guid loanProductId,
        decimal principalAmount,
        decimal interestRate,
        InterestCalculationMethod interestMethod,
        int termMonths,
        int minGuarantorsRequired,
        string submittedByUserId)
    {
        LoanNumber = loanNumber;
        MemberId = memberId;
        LoanProductId = loanProductId;
        PrincipalAmount = principalAmount;
        InterestRate = interestRate;
        InterestMethod = interestMethod;
        TermMonths = termMonths;
        MinGuarantorsRequired = minGuarantorsRequired;
        SubmittedByUserId = submittedByUserId;
        Status = LoanStatus.Draft;
    }

    /// <summary>
    /// Creates a new loan application (the "maker" step). Product terms (interest rate, method,
    /// guarantor requirement) are snapshotted at application time so later product changes don't
    /// retroactively affect loans already in flight.
    /// </summary>
    public static Loan Apply(string loanNumber, Guid memberId, LoanProduct product, decimal principalAmount, int termMonths, string submittedByUserId)
    {
        Guard.AgainstNullOrWhiteSpace(loanNumber, nameof(loanNumber));
        Guard.AgainstNullOrWhiteSpace(submittedByUserId, nameof(submittedByUserId));
        Guard.AgainstNegativeOrZero(principalAmount, nameof(principalAmount));
        ArgumentNullException.ThrowIfNull(product);

        if (!product.IsActive)
        {
            throw new DomainException($"Loan product '{product.Name}' is not active.");
        }

        if (termMonths <= 0 || termMonths > product.MaxTermMonths)
        {
            throw new DomainException($"Loan term must be between 1 and {product.MaxTermMonths} months for this product.");
        }

        return new Loan(
            loanNumber.Trim(),
            memberId,
            product.Id,
            principalAmount,
            product.InterestRate,
            product.InterestMethod,
            termMonths,
            product.MinGuarantors,
            submittedByUserId.Trim());
    }

    public Guarantor AddGuarantor(Guid guarantorMemberId, decimal guaranteedAmount, DateTime guaranteedAtUtc)
    {
        if (Status is not (LoanStatus.Draft or LoanStatus.PendingApproval))
        {
            throw new DomainException($"Cannot add a guarantor to a loan in {Status} status.");
        }

        if (guarantorMemberId == MemberId)
        {
            throw new DomainException("A member cannot guarantee their own loan.");
        }

        if (_guarantors.Any(g => g.MemberId == guarantorMemberId && g.Status == GuarantorStatus.Active))
        {
            throw new DomainException("This member is already guaranteeing this loan.");
        }

        var guarantor = Guarantor.Create(Id, guarantorMemberId, guaranteedAmount, guaranteedAtUtc);
        _guarantors.Add(guarantor);
        return guarantor;
    }

    public void RemoveGuarantor(Guid guarantorId)
    {
        if (Status is not (LoanStatus.Draft or LoanStatus.PendingApproval))
        {
            throw new DomainException($"Cannot remove a guarantor from a loan in {Status} status.");
        }

        var guarantor = _guarantors.FirstOrDefault(g => g.Id == guarantorId)
            ?? throw new DomainException("Guarantor not found on this loan.");

        _guarantors.Remove(guarantor);
    }

    public void Submit()
    {
        if (Status != LoanStatus.Draft)
        {
            throw new DomainException($"Only draft loans can be submitted for approval. Current status: {Status}.");
        }

        if (!IsFullyGuaranteed)
        {
            throw new DomainException("Loan does not meet the minimum guarantor requirement for its product.");
        }

        Status = LoanStatus.PendingApproval;
    }

    /// <summary>
    /// Records the "checker" decision. Enforces maker-checker segregation of duties: the
    /// approver must be a different user than whoever submitted the application.
    /// </summary>
    public LoanApproval RecordApproval(string approverUserId, bool approved, string? comments, DateTime decisionDateUtc, int approvalLevel = 1)
    {
        Guard.AgainstNullOrWhiteSpace(approverUserId, nameof(approverUserId));

        if (Status != LoanStatus.PendingApproval)
        {
            throw new DomainException($"Only loans pending approval can be decided on. Current status: {Status}.");
        }

        var trimmedApproverId = approverUserId.Trim();
        if (string.Equals(trimmedApproverId, SubmittedByUserId, StringComparison.OrdinalIgnoreCase))
        {
            throw new SegregationOfDutiesViolationException(
                "The approver (checker) must be different from the member who submitted (made) the loan application.");
        }

        var decision = approved ? ApprovalDecision.Approved : ApprovalDecision.Rejected;
        var approval = LoanApproval.Create(Id, approvalLevel, trimmedApproverId, decision, comments, decisionDateUtc);
        _approvals.Add(approval);

        Status = approved ? LoanStatus.Approved : LoanStatus.Rejected;

        return approval;
    }

    public void Disburse(DateOnly disbursementDate)
    {
        if (Status != LoanStatus.Approved)
        {
            throw new DomainException($"Only approved loans can be disbursed. Current status: {Status}.");
        }

        var calculator = AmortizationScheduleCalculatorFactory.GetCalculator(InterestMethod);
        var installments = calculator.Calculate(PrincipalAmount, InterestRate, TermMonths, disbursementDate);

        _amortizationSchedule.Clear();
        foreach (var installment in installments)
        {
            _amortizationSchedule.Add(AmortizationScheduleEntry.Create(
                Id,
                installment.InstallmentNumber,
                installment.DueDate,
                installment.PrincipalDue,
                installment.InterestDue,
                installment.OutstandingBalance));
        }

        DisbursementDate = disbursementDate;
        MaturityDate = installments.Count > 0 ? installments[^1].DueDate : disbursementDate.AddMonths(TermMonths);
        Status = LoanStatus.Active;
    }

    /// <summary>
    /// Allocates a repayment: outstanding penalties first (oldest first), then installments in
    /// due-date order, interest before principal within each installment. Any leftover after all
    /// obligations are satisfied is not tracked as a separate credit - callers should not post
    /// more than the outstanding balance.
    /// </summary>
    public RepaymentTransaction PostRepayment(decimal amount, PaymentChannel channel, DateTime transactionDateUtc, string? reference = null)
    {
        Guard.AgainstNegativeOrZero(amount, nameof(amount));

        if (Status is not (LoanStatus.Active or LoanStatus.InArrears))
        {
            throw new DomainException($"Cannot post a repayment to a loan in {Status} status.");
        }

        var remaining = amount;
        var penaltyPortion = 0m;
        var principalPortion = 0m;
        var interestPortion = 0m;

        foreach (var penalty in _penaltyCharges.Where(p => !p.IsWaived && p.OutstandingAmount > 0).OrderBy(p => p.ChargeDate))
        {
            if (remaining <= 0)
            {
                break;
            }

            var before = penalty.OutstandingAmount;
            remaining = penalty.ApplyPayment(remaining);
            penaltyPortion += before - penalty.OutstandingAmount;
        }

        foreach (var installment in _amortizationSchedule.Where(e => !e.IsPaid).OrderBy(e => e.InstallmentNumber))
        {
            if (remaining <= 0)
            {
                break;
            }

            var interestBefore = installment.InterestPaid;
            var principalBefore = installment.PrincipalPaid;
            remaining = installment.ApplyPayment(remaining);
            interestPortion += installment.InterestPaid - interestBefore;
            principalPortion += installment.PrincipalPaid - principalBefore;
        }

        var repayment = RepaymentTransaction.Create(Id, amount, principalPortion, interestPortion, penaltyPortion, transactionDateUtc, channel, reference);
        _repayments.Add(repayment);

        if (_amortizationSchedule.Count > 0 && _amortizationSchedule.All(e => e.IsPaid) && OutstandingPenalties == 0)
        {
            Status = LoanStatus.Closed;
            ReleaseGuarantors();
        }
        else if (Status == LoanStatus.InArrears && IsCurrentAsOf(transactionDateUtc))
        {
            Status = LoanStatus.Active;
        }

        return repayment;
    }

    public PenaltyCharge ApplyPenalty(decimal amount, string reason, DateOnly chargeDate)
    {
        if (Status is not (LoanStatus.Active or LoanStatus.InArrears))
        {
            throw new DomainException($"Cannot apply a penalty to a loan in {Status} status.");
        }

        var penalty = PenaltyCharge.Create(Id, amount, chargeDate, reason);
        _penaltyCharges.Add(penalty);

        if (Status == LoanStatus.Active)
        {
            Status = LoanStatus.InArrears;
        }

        return penalty;
    }

    public void MarkInArrears()
    {
        if (Status != LoanStatus.Active)
        {
            throw new DomainException($"Only active loans can be marked in arrears. Current status: {Status}.");
        }

        Status = LoanStatus.InArrears;
    }

    public void WriteOff(string reason)
    {
        Guard.AgainstNullOrWhiteSpace(reason, nameof(reason));

        if (Status is not (LoanStatus.Active or LoanStatus.InArrears))
        {
            throw new DomainException($"Cannot write off a loan in {Status} status.");
        }

        Status = LoanStatus.WrittenOff;
        ReleaseGuarantors();
    }

    private bool IsCurrentAsOf(DateTime transactionDateUtc)
    {
        var asOfDate = DateOnly.FromDateTime(transactionDateUtc);
        return _amortizationSchedule.Where(e => e.DueDate <= asOfDate).All(e => e.IsPaid);
    }

    private void ReleaseGuarantors()
    {
        foreach (var guarantor in _guarantors.Where(g => g.Status == GuarantorStatus.Active))
        {
            guarantor.Release();
        }
    }
}
