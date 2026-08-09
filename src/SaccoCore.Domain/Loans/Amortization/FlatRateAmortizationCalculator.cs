using SaccoCore.Domain.Products;

namespace SaccoCore.Domain.Loans.Amortization;

/// <summary>
/// Interest is charged on the original principal for the full term and spread evenly across
/// installments, regardless of how much principal has already been repaid.
/// </summary>
public sealed class FlatRateAmortizationCalculator : IAmortizationScheduleCalculator
{
    public InterestCalculationMethod Method => InterestCalculationMethod.FlatRate;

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

        var totalInterest = principal * (annualInterestRate / 100m) * termMonths / 12m;
        var principalPerInstallment = Math.Round(principal / termMonths, 2, MidpointRounding.AwayFromZero);
        var interestPerInstallment = Math.Round(totalInterest / termMonths, 2, MidpointRounding.AwayFromZero);

        var installments = new List<ScheduleInstallment>(termMonths);
        var outstanding = principal;

        for (var installmentNumber = 1; installmentNumber <= termMonths; installmentNumber++)
        {
            var principalDue = installmentNumber == termMonths ? outstanding : principalPerInstallment;
            outstanding = Math.Max(0m, outstanding - principalDue);

            installments.Add(new ScheduleInstallment(installmentNumber, startDate.AddMonths(installmentNumber), principalDue, interestPerInstallment, outstanding));
        }

        return installments;
    }
}
