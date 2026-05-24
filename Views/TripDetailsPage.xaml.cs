using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class TripDetailsPage : ContentPage
{
    public TripDetailsPage(TripDetailsPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
