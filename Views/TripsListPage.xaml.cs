using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class TripsListPage : ContentPage
{
    public TripsListPage(TripsListPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is TripsListPageViewModel viewModel)
            viewModel.GetAllTripsCommand?.Execute(null);
    }
}
