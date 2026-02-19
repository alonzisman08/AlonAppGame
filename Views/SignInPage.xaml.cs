using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class SignInPage : ContentPage
{
  
    public SignInPage(SignInPageViewModel viewModel)
    {
        InitializeComponent();

        this.BindingContext = viewModel;
    }
}

