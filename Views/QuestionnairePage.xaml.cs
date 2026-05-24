using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class QuestionnairePage : ContentPage
{
    public QuestionnairePage(QuestionnairePageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
