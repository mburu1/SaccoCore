using FluentValidation;

namespace SaccoCore.Application.Loans.Commands.ApproveLoan;

public class ApproveLoanCommandValidator : AbstractValidator<ApproveLoanCommand>
{
    public ApproveLoanCommandValidator()
    {
        RuleFor(x => x.LoanId).NotEmpty();
        RuleFor(x => x.Comments).MaximumLength(1000);
        RuleFor(x => x.Comments)
            .NotEmpty()
            .WithMessage("A reason is required when rejecting a loan.")
            .When(x => !x.Approved);
    }
}
