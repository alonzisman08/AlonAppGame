using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class UserDetailsPage : ContentPage
{
	public UserDetailsPage()
	{
		InitializeComponent();
        BindingContext = new UserDetailsPageViewModel();
    }
}