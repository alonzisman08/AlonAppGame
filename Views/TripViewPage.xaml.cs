using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class TripViewPage : ContentPage
{
    public TripViewPage(TripViewPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
