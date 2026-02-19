using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class UsersListPage : ContentPage
{
	public UsersListPage(UsersListPageViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Optionally, you can call a method to load data when the page appears
        if (BindingContext is UsersListPageViewModel viewModel)
        {

            viewModel.GetAllUsersCommand?.Execute(null);

        }
    }
}