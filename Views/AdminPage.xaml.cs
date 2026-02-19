using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class AdminPage : ContentPage
{
	public AdminPage(AdminPageViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}