namespace SaccoCore.Mobile.Models;

// Mirrors SaccoCore.Application.Loans.Commands.ApplyForLoan.ApplyForLoanCommand. There is no
// authentication wired up yet anywhere in the system, so MemberId is supplied directly rather
// than inferred from a signed-in session - consistent with how the Angular ops portal works today.
public class LoanApplicationRequest
{
    public Guid MemberId { get; set; }
    public Guid LoanProductId { get; set; }
    public decimal PrincipalAmount { get; set; }
    public int TermMonths { get; set; }
    public List<GuarantorNomination> Guarantors { get; set; } = [];
}
