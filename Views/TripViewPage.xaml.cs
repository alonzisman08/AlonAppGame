using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class TripViewPage : ContentPage
{
    public TripViewPage()
    {
        InitializeComponent();
        BindingContext = new TripViewPageViewModel();
    }
}
