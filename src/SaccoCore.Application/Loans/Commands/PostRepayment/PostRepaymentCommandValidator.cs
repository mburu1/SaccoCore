using FluentValidation;

namespace SaccoCore.Application.Loans.Commands.PostRepayment;

public class PostRepaymentCommandValidator : AbstractValidator<PostRepaymentCommand>
{
    public PostRepaymentCommandValidator()
    {
        RuleFor(x => x.LoanId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Reference).MaximumLength(100);
    }
}
