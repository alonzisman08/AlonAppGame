using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class MyTripsPage : ContentPage
{
    public MyTripsPage(MyTripsPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is MyTripsPageViewModel vm)
            vm.LoadTripsCommand?.Execute(null);
    }
}
