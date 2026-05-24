using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class UserDetailsPage : ContentPage
{
	public UserDetailsPage(UserDetailsPageViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}