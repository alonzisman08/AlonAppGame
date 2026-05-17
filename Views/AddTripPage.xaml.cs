using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class AddTripPage : ContentPage
{
    public AddTripPage()
    {
        InitializeComponent();
        BindingContext = new AddTripPageViewModel();
    }
}
