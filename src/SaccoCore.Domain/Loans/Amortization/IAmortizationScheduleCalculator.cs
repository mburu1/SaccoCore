using SaccoCore.Domain.Products;

namespace SaccoCore.Domain.Loans.Amortization;

public readonly record struct ScheduleInstallment(
    int InstallmentNumber,
    DateOnly DueDate,
    decimal PrincipalDue,
    decimal InterestDue,
    decimal OutstandingBalance)
{
    public decimal TotalDue => PrincipalDue + InterestDue;
}

public interface IAmortizationScheduleCalculator
{
    InterestCalculationMethod Method { get; }

    IReadOnlyList<ScheduleInstallment> Calculate(decimal principal, decimal annualInterestRate, int termMonths, DateOnly startDate);
}
