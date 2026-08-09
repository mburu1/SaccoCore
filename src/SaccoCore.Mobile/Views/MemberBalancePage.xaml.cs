using SaccoCore.Mobile.ViewModels;

namespace SaccoCore.Mobile.Views;

public partial class MemberBalancePage : ContentPage
{
    public MemberBalancePage(MemberBalanceViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
