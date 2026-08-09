using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SaccoCore.Mobile.Models;
using SaccoCore.Mobile.Services;

namespace SaccoCore.Mobile.ViewModels;

public partial class MemberBalanceViewModel : ObservableObject
{
    private readonly IApiService _apiService;

    [ObservableProperty]
    private string memberIdInput = string.Empty;

    [NotifyPropertyChangedFor(nameof(HasBalance))]
    [ObservableProperty]
    private MemberBalance? balance;

    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    [ObservableProperty]
    private bool isBusy;

    [NotifyPropertyChangedFor(nameof(HasError))]
    [ObservableProperty]
    private string? errorMessage;

    public bool IsNotBusy => !IsBusy;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public bool HasBalance => Balance is not null;

    public MemberBalanceViewModel(IApiService apiService)
    {
        _apiService = apiService;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        ErrorMessage = null;
        Balance = null;

        if (!Guid.TryParse(MemberIdInput, out var memberId))
        {
            ErrorMessage = "Enter a valid member ID.";
            return;
        }

        IsBusy = true;
        try
        {
            Balance = await _apiService.GetMemberBalanceAsync(memberId, CancellationToken.None);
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
}
