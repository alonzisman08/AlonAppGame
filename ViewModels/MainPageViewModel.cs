using System.Windows.Input;

namespace AlonAppGame.ViewModels
{
    public class MainPageViewModel : ViewModelBase
    {
        public ICommand StartQuestionnaireCommand { get; }

        public MainPageViewModel()
        {
            StartQuestionnaireCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("QuestionnairePage");
            });
        }
    }
}
