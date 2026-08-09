using SaccoCore.Mobile.ViewModels;

namespace SaccoCore.Mobile.Views;

public partial class LoanApplicationPage : ContentPage
{
    public LoanApplicationPage(LoanApplicationViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
