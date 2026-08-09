using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SaccoCore.Mobile.Models;
using SaccoCore.Mobile.Services;

namespace SaccoCore.Mobile.ViewModels;

/// <summary>
/// Uses three fixed guarantor slots rather than a dynamic add/remove list - a reasonable
/// simplification for a mobile form (matches the common minimum-guarantor requirement) without
/// the complexity of an editable CollectionView item template. Empty slots are simply omitted.
/// </summary>
public partial class LoanApplicationViewModel : ObservableObject
{
    private readonly IApiService _apiService;

    [ObservableProperty]
    private string memberId = string.Empty;

    [ObservableProperty]
    private string loanProductId = string.Empty;

    [ObservableProperty]
    private decimal principalAmount;

    [ObservableProperty]
    private int termMonths = 12;

    [ObservableProperty]
    private string guarantor1MemberId = string.Empty;

    [ObservableProperty]
    private decimal guarantor1Amount;

    [ObservableProperty]
    private string guarantor2MemberId = string.Empty;

    [ObservableProperty]
    private decimal guarantor2Amount;

    [ObservableProperty]
    private string guarantor3MemberId = string.Empty;

    [ObservableProperty]
    private decimal guarantor3Amount;

    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    [ObservableProperty]
    private bool isBusy;

    [NotifyPropertyChangedFor(nameof(HasError))]
    [ObservableProperty]
    private string? errorMessage;

    [NotifyPropertyChangedFor(nameof(HasSuccess))]
    [ObservableProperty]
    private string? successMessage;

    public bool IsNotBusy => !IsBusy;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public bool HasSuccess => !string.IsNullOrEmpty(SuccessMessage);

    public LoanApplicationViewModel(IApiService apiService)
    {
        _apiService = apiService;
    }

    [RelayCommand]
    private async Task SubmitAsync()
    {
        ErrorMessage = null;
        SuccessMessage = null;

        if (!Guid.TryParse(MemberId, out var memberGuid))
        {
            ErrorMessage = "Enter a valid member ID.";
            return;
        }

        if (!Guid.TryParse(LoanProductId, out var productGuid))
        {
            ErrorMessage = "Enter a valid loan product ID.";
            return;
        }

        if (PrincipalAmount <= 0 || TermMonths <= 0)
        {
            ErrorMessage = "Principal amount and term must be greater than zero.";
            return;
        }

        var request = new LoanApplicationRequest
        {
            MemberId = memberGuid,
            LoanProductId = productGuid,
            PrincipalAmount = PrincipalAmount,
            TermMonths = TermMonths,
            Guarantors = BuildGuarantors(),
        };

        IsBusy = true;
        try
        {
            var loanId = await _apiService.ApplyForLoanAsync(request, CancellationToken.None);
            SuccessMessage = $"Application submitted. Loan ID: {loanId}";
        }
        catch (ApiException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Could not reach the server. Check your connection and try again.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private List<GuarantorNomination> BuildGuarantors()
    {
        var guarantors = new List<GuarantorNomination>();

        TryAddGuarantor(Guarantor1MemberId, Guarantor1Amount, guarantors);
        TryAddGuarantor(Guarantor2MemberId, Guarantor2Amount, guarantors);
        TryAddGuarantor(Guarantor3MemberId, Guarantor3Amount, guarantors);

        return guarantors;
    }

    private static void TryAddGuarantor(string guarantorMemberId, decimal amount, List<GuarantorNomination> guarantors)
    {
        if (Guid.TryParse(guarantorMemberId, out var guarantorId) && amount > 0)
        {
            guarantors.Add(new GuarantorNomination { MemberId = guarantorId, GuaranteedAmount = amount });
        }
    }
}
