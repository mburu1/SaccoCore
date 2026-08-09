namespace SaccoCore.Mobile.Models;

// Mirrors SaccoCore.Application.Loans.Commands.ApplyForLoan.GuarantorNomination.
public class GuarantorNomination
{
    public Guid MemberId { get; set; }
    public decimal GuaranteedAmount { get; set; }
}
