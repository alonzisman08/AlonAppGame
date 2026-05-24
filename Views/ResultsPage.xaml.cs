using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class ResultsPage : ContentPage
{
    public ResultsPage(ResultsPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
