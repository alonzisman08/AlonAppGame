using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class AddTripPage : ContentPage
{
    public AddTripPage(AddTripPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
