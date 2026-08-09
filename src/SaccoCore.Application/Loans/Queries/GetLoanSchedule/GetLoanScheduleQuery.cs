using MediatR;

namespace SaccoCore.Application.Loans.Queries.GetLoanSchedule;

public record AmortizationScheduleEntryDto(
    int InstallmentNumber,
    DateOnly DueDate,
    decimal PrincipalDue,
    decimal InterestDue,
    decimal TotalDue,
    decimal OutstandingBalance,
    bool IsPaid);

public record GetLoanScheduleQuery(Guid LoanId) : IRequest<IReadOnlyCollection<AmortizationScheduleEntryDto>>;
