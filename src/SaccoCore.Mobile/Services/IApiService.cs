using SaccoCore.Mobile.Models;

namespace SaccoCore.Mobile.Services;

public interface IApiService
{
    Task<MemberBalance> GetMemberBalanceAsync(Guid memberId, CancellationToken cancellationToken);

    Task<Guid> ApplyForLoanAsync(LoanApplicationRequest request, CancellationToken cancellationToken);

    Task<StkPushResult> InitiateMpesaStkPushAsync(MpesaStkPushRequest request, CancellationToken cancellationToken);

    Task ConfirmRepaymentAsync(Guid loanId, PostRepaymentRequest request, CancellationToken cancellationToken);
}
