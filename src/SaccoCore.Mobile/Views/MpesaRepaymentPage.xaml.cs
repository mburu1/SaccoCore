using SaccoCore.Mobile.ViewModels;

namespace SaccoCore.Mobile.Views;

public partial class MpesaRepaymentPage : ContentPage
{
    public MpesaRepaymentPage(MpesaRepaymentViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
