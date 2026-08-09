using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SaccoCore.Mobile.Models;
using SaccoCore.Mobile.Services;

namespace SaccoCore.Mobile.ViewModels;

/// <summary>
/// A two-step flow: (1) send the STK push prompt, (2) once the member has paid and received
/// their M-Pesa confirmation SMS, they confirm here with the receipt number, which posts the
/// repayment to the loan. The Api does not yet auto-apply payments from the M-Pesa callback
/// (PaymentTransaction has no link back to which loan it's for), so this manual confirmation
/// step is the real, working path today rather than a stand-in for automation that doesn't exist.
/// </summary>
public partial class MpesaRepaymentViewModel : ObservableObject
{
    private readonly IApiService _apiService;

    [ObservableProperty]
    private string loanId = string.Empty;

    [ObservableProperty]
    private string phoneNumber = string.Empty;

    [ObservableProperty]
    private decimal amount;

    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool stkPushSent;

    [NotifyPropertyChangedFor(nameof(HasStatus))]
    [ObservableProperty]
    private string? statusMessage;

    [NotifyPropertyChangedFor(nameof(HasError))]
    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private string mpesaReceiptNumber = string.Empty;

    [NotifyPropertyChangedFor(nameof(IsNotConfirming))]
    [ObservableProperty]
    private bool confirming;

    public bool IsNotBusy => !IsBusy;

    public bool IsNotConfirming => !Confirming;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public bool HasStatus => !string.IsNullOrEmpty(StatusMessage);

    public MpesaRepaymentViewModel(IApiService apiService)
    {
        _apiService = apiService;
    }

    [RelayCommand]
    private async Task SendStkPushAsync()
    {
        ErrorMessage = null;
        StatusMessage = null;

        if (string.IsNullOrWhiteSpace(LoanId))
        {
            ErrorMessage = "Enter the loan ID you're repaying.";
            return;
        }

        if (string.IsNullOrWhiteSpace(PhoneNumber) || Amount <= 0)
        {
            ErrorMessage = "Enter a phone number and an amount greater than zero.";
            return;
        }

        var request = new MpesaStkPushRequest
        {
            PhoneNumber = PhoneNumber,
            Amount = Amount,
            AccountReference = LoanId,
            TransactionDescription = "Loan repayment",
        };

        IsBusy = true;
        try
        {
            var result = await _apiService.InitiateMpesaStkPushAsync(request, CancellationToken.None);

            if (result.Success)
            {
                StkPushSent = true;
                StatusMessage = "Payment prompt sent. Complete it on your phone, then confirm below once you receive the M-Pesa SMS.";
            }
            else
            {
                ErrorMessage = result.ErrorMessage ?? "The payment prompt could not be sent.";
            }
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

    [RelayCommand]
    private async Task ConfirmRepaymentAsync()
    {
        ErrorMessage = null;

        if (!Guid.TryParse(LoanId, out var loanGuid))
        {
            ErrorMessage = "Enter a valid loan ID.";
            return;
        }

        if (string.IsNullOrWhiteSpace(MpesaReceiptNumber))
        {
            ErrorMessage = "Enter the M-Pesa receipt number from your confirmation SMS.";
            return;
        }

        var request = new PostRepaymentRequest
        {
            Amount = Amount,
            Channel = "MpesaDaraja",
            Reference = MpesaReceiptNumber,
        };

        Confirming = true;
        try
        {
            await _apiService.ConfirmRepaymentAsync(loanGuid, request, CancellationToken.None);
            StatusMessage = "Repayment recorded. Thank you.";
            StkPushSent = false;
            MpesaReceiptNumber = string.Empty;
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
            Confirming = false;
        }
    }
}
