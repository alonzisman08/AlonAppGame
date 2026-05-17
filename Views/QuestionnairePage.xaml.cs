using AlonAppGame.ViewModels;

namespace AlonAppGame.Views;

public partial class QuestionnairePage : ContentPage
{
    public QuestionnairePage()
    {
        InitializeComponent();
        BindingContext = new QuestionnairePageViewModel();
    }
}
