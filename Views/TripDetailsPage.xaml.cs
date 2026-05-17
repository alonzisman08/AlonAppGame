using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class TripDetailsPage : ContentPage
{
    public TripDetailsPage()
    {
        InitializeComponent();
        BindingContext = new TripDetailsPageViewModel();
    }
}
