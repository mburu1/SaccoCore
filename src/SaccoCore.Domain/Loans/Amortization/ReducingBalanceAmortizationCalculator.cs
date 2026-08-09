using SaccoCore.Domain.Products;

namespace SaccoCore.Domain.Loans.Amortization;

/// <summary>
/// Level (annuity) installments: interest is charged on the outstanding balance each period,
/// so the interest portion shrinks and the principal portion grows over the life of the loan.
/// </summary>
public sealed class ReducingBalanceAmortizationCalculator : IAmortizationScheduleCalculator
{
    public InterestCalculationMethod Method => InterestCalculationMethod.ReducingBalance;

    public IReadOnlyList<ScheduleInstallment> Calculate(decimal principal, decimal annualInterestRate, int termMonths, DateOnly startDate)
    {
        if (principal <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(principal), "Principal must be greater than zero.");
        }

        if (termMonths <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(termMonths), "Term must be greater than zero months.");
        }

        var monthlyRate = annualInterestRate / 12m / 100m;
        var payment = monthlyRate == 0m
            ? principal / termMonths
            : principal * monthlyRate / (1 - CompoundFactor(1 + monthlyRate, -termMonths));

        var installments = new List<ScheduleInstallment>(termMonths);
        var outstanding = principal;

        for (var installmentNumber = 1; installmentNumber <= termMonths; installmentNumber++)
        {
            var interestDue = Math.Round(outstanding * monthlyRate, 2, MidpointRounding.AwayFromZero);
            var principalDue = installmentNumber == termMonths
                ? outstanding
                : Math.Round(payment - interestDue, 2, MidpointRounding.AwayFromZero);

            outstanding = Math.Max(0m, outstanding - principalDue);

            installments.Add(new ScheduleInstallment(installmentNumber, startDate.AddMonths(installmentNumber), principalDue, interestDue, outstanding));
        }

        return installments;
    }

    private static decimal CompoundFactor(decimal baseValue, int exponent)
        => (decimal)Math.Pow((double)baseValue, exponent);
}
