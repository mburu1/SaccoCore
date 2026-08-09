using SaccoCore.Domain.Products;

namespace SaccoCore.Domain.Loans.Amortization;

public static class AmortizationScheduleCalculatorFactory
{
    private static readonly IReadOnlyDictionary<InterestCalculationMethod, IAmortizationScheduleCalculator> Calculators =
        new IAmortizationScheduleCalculator[]
        {
            new ReducingBalanceAmortizationCalculator(),
            new FlatRateAmortizationCalculator(),
        }.ToDictionary(calculator => calculator.Method);

    public static IAmortizationScheduleCalculator GetCalculator(InterestCalculationMethod method)
    {
        if (!Calculators.TryGetValue(method, out var calculator))
        {
            throw new NotSupportedException($"No amortization calculator is registered for '{method}'.");
        }

        return calculator;
    }
}
