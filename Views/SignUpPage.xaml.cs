using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class SignUpPage : ContentPage
{
	public SignUpPage()
	{
		InitializeComponent();
        BindingContext = new SignUpPageViewModel();
    }
}