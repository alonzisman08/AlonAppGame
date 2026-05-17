using AlonAppGame.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace AlonAppGame.ViewModels
{
    public class QuestionnairePageViewModel : ViewModelBase
    {
        private bool _hasWater;

        public bool HasWater
        {
            get => _hasWater;
            set { _hasWater = value; OnPropertyChanged(); }
        }

        public ObservableCollection<SelectableOption> RegionOptions { get; } = new()
        {
            new SelectableOption("North"),
            new SelectableOption("Center"),
            new SelectableOption("South")
        };

        public ObservableCollection<SelectableOption> SeasonOptions { get; } = new()
        {
            new SelectableOption("Summer"),
            new SelectableOption("Winter"),
            new SelectableOption("Spring"),
            new SelectableOption("Autumn"),
            new SelectableOption("All Year")
        };

        public ObservableCollection<SelectableOption> TrailLengthOptions { get; } = new()
        {
            new SelectableOption("0-5 km"),
            new SelectableOption("5-10 km"),
            new SelectableOption("10-20 km"),
            new SelectableOption("20+ km")
        };

        public ObservableCollection<SelectableOption> DurationOptions { get; } = new()
        {
            new SelectableOption("1-3 Hours"),
            new SelectableOption("3-5 Hours"),
            new SelectableOption("5-8 Hours"),
            new SelectableOption("Full Day+")
        };

        public ObservableCollection<SelectableOption> DifficultyOptions { get; } = new()
        {
            new SelectableOption("Easy"),
            new SelectableOption("Medium"),
            new SelectableOption("Hard"),
            new SelectableOption("Expert")
        };

        public ICommand ToggleOptionCommand { get; }
        public ICommand FindTripsCommand { get; }

        public QuestionnairePageViewModel()
        {
            ToggleOptionCommand = new Command<SelectableOption>(option =>
            {
                option.IsSelected = !option.IsSelected;
            });

            FindTripsCommand = new Command(async () => await FindTrips());
        }

        private async Task FindTrips()
        {
            var selectedRegions = RegionOptions.Where(o => o.IsSelected).Select(o => o.Name).ToList();
            var selectedSeasons = SeasonOptions.Where(o => o.IsSelected).Select(o => o.Name).ToList();
            var selectedLengths = TrailLengthOptions.Where(o => o.IsSelected).Select(o => o.Name).ToList();
            var selectedDurations = DurationOptions.Where(o => o.IsSelected).Select(o => o.Name).ToList();
            var selectedDifficulties = DifficultyOptions.Where(o => o.IsSelected).Select(o => o.Name).ToList();

            if (selectedRegions.Count == 0 && selectedSeasons.Count == 0 &&
                selectedLengths.Count == 0 && selectedDurations.Count == 0 &&
                selectedDifficulties.Count == 0)
            {
                await ShowAlert("Error", "Please select at least one option in any category");
                return;
            }

            var preferences = new UserPreferences
            {
                Regions = selectedRegions,
                Seasons = selectedSeasons,
                TrailLengthRanges = selectedLengths,
                DurationRanges = selectedDurations,
                HasWater = HasWater,
                DifficultyLevels = selectedDifficulties
            };

            var navParam = new Dictionary<string, object>
            {
                { "UserPreferences", preferences }
            };

            await Shell.Current.GoToAsync("ResultsPage", navParam);
        }

        private async Task ShowAlert(string title, string message)
        {
            var page = Application.Current?.Windows[0].Page;
            if (page != null)
                await page.DisplayAlert(title, message, "OK");
        }
    }
}
