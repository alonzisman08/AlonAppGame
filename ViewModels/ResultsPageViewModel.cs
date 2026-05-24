using AlonAppGame.Models;
using AlonAppGame.Service.DBService;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace AlonAppGame.ViewModels
{
    [QueryProperty(nameof(Preferences), "UserPreferences")]
    public class ResultsPageViewModel : ViewModelBase
    {
        private UserPreferences _preferences;
        private ObservableCollection<TripMatch> _results = new();

        public UserPreferences Preferences
        {
            get => _preferences;
            set
            {
                _preferences = value;
                OnPropertyChanged();
                _ = LoadResults();
            }
        }

        public ObservableCollection<TripMatch> Results
        {
            get => _results;
            set { _results = value; OnPropertyChanged(); }
        }

        private TripMatch? _selectedResult;
        public TripMatch? SelectedResult
        {
            get => _selectedResult;
            set
            {
                if (_selectedResult != value)
                {
                    _selectedResult = value;
                    OnPropertyChanged();
                    if (_selectedResult != null)
                        GoToTripView(_selectedResult.Trip);
                }
            }
        }

        private readonly ITripRepository _tripRepository;

        public ResultsPageViewModel(ITripRepository tripRepository)
        {
            _tripRepository = tripRepository;
        }

        private async Task LoadResults()
        {
            var allTrips = await _tripRepository.GetTripsAsync();

            if (Preferences.HasWater)
                allTrips = allTrips.Where(t => t.HasWater).ToList();

            var matches = new List<TripMatch>();

            foreach (var trip in allTrips)
            {
                int score = CalculateMatch(trip);
                if (score >= 50)
                    matches.Add(new TripMatch { Trip = trip, MatchPercent = score });
            }

            matches = matches.OrderByDescending(m => m.MatchPercent).ToList();

            Results.Clear();
            foreach (var m in matches)
                Results.Add(m);
        }

        private int CalculateMatch(Trip trip)
        {
            int totalCategories = 0;
            int matchedCategories = 0;

            if (Preferences.Regions.Count > 0)
            {
                totalCategories++;
                if (trip.Regions.Any(r => Preferences.Regions.Contains(r)))
                    matchedCategories++;
            }

            if (Preferences.Seasons.Count > 0)
            {
                totalCategories++;
                if (trip.Seasons.Any(s => Preferences.Seasons.Contains(s)))
                    matchedCategories++;
            }

            if (Preferences.TrailLengthRanges.Count > 0)
            {
                totalCategories++;
                if (trip.TrailLengthRanges.Any(t => Preferences.TrailLengthRanges.Contains(t)))
                    matchedCategories++;
            }

            if (Preferences.DurationRanges.Count > 0)
            {
                totalCategories++;
                if (trip.DurationRanges.Any(d => Preferences.DurationRanges.Contains(d)))
                    matchedCategories++;
            }

            if (Preferences.DifficultyLevels.Count > 0)
            {
                totalCategories++;
                if (trip.DifficultyLevels.Any(d => Preferences.DifficultyLevels.Contains(d)))
                    matchedCategories++;
            }

            if (totalCategories == 0)
                return 0;

            return (int)Math.Round((double)matchedCategories / totalCategories * 100);
        }

        private async void GoToTripView(Trip trip)
        {
            var navParam = new Dictionary<string, object>
            {
                { "TripToView", trip }
            };
            await Shell.Current.GoToAsync("TripViewPage", navParam);
            SelectedResult = null;
        }
    }
}
