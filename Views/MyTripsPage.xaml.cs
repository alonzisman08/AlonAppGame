using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class MyTripsPage : ContentPage
{
    public MyTripsPage()
    {
        InitializeComponent();
        BindingContext = new MyTripsPageViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is MyTripsPageViewModel vm)
            vm.LoadTripsCommand?.Execute(null);
    }
}
