using FluentValidation;

namespace SaccoCore.Application.Loans.Commands.ApplyForLoan;

public class ApplyForLoanCommandValidator : AbstractValidator<ApplyForLoanCommand>
{
    public ApplyForLoanCommandValidator()
    {
        RuleFor(x => x.MemberId).NotEmpty();
        RuleFor(x => x.LoanProductId).NotEmpty();
        RuleFor(x => x.PrincipalAmount).GreaterThan(0);
        RuleFor(x => x.TermMonths).GreaterThan(0);
        RuleFor(x => x.Guarantors).NotNull();

        RuleForEach(x => x.Guarantors).ChildRules(guarantor =>
        {
            guarantor.RuleFor(g => g.MemberId).NotEmpty();
            guarantor.RuleFor(g => g.GuaranteedAmount).GreaterThan(0);
        });

        RuleFor(x => x.Guarantors)
            .Must(guarantors => guarantors.Select(g => g.MemberId).Distinct().Count() == guarantors.Count)
            .WithMessage("The same member cannot be nominated as a guarantor more than once.")
            .When(x => x.Guarantors is not null);
    }
}
