using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class ResultsPage : ContentPage
{
    public ResultsPage()
    {
        InitializeComponent();
        BindingContext = new ResultsPageViewModel();
    }
}
