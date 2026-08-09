namespace SaccoCore.Mobile.Models;

// Mirrors SaccoCore.Application.Members.Queries.GetMemberBalance.MemberBalanceDto.
public class MemberBalance
{
    public Guid MemberId { get; set; }
    public string MemberNumber { get; set; } = string.Empty;
    public decimal ShareBalance { get; set; }
    public decimal SavingsBalance { get; set; }
    public decimal OutstandingLoanBalance { get; set; }
}
