using AlonAppGame.Models;
using AlonAppGame.Service.DBService;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace AlonAppGame.ViewModels
{
    public class AddTripPageViewModel : ViewModelBase
    {
        private string? _tripName;
        private bool _hasWater;
        private bool _isSaving;

        public string? TripName
        {
            get => _tripName;
            set { _tripName = value; OnPropertyChanged(); }
        }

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
        public ICommand SaveTripCommand { get; }

        private readonly ITripRepository _tripRepository;

        public AddTripPageViewModel(ITripRepository tripRepository)
        {
            _tripRepository = tripRepository;

            ToggleOptionCommand = new Command<SelectableOption>(option =>
            {
                option.IsSelected = !option.IsSelected;
            });

            SaveTripCommand = new Command(async () => await SaveTrip());
        }

        private async Task SaveTrip()
        {
            if (_isSaving) return;
            _isSaving = true;

            try
            {
                if (string.IsNullOrWhiteSpace(TripName))
                {
                    await ShowAlert("Error", "Please enter a trip name");
                    return;
                }

                var selectedRegions = RegionOptions.Where(o => o.IsSelected).Select(o => o.Name).ToList();
                var selectedSeasons = SeasonOptions.Where(o => o.IsSelected).Select(o => o.Name).ToList();
                var selectedLengths = TrailLengthOptions.Where(o => o.IsSelected).Select(o => o.Name).ToList();
                var selectedDurations = DurationOptions.Where(o => o.IsSelected).Select(o => o.Name).ToList();
                var selectedDifficulties = DifficultyOptions.Where(o => o.IsSelected).Select(o => o.Name).ToList();

                if (selectedRegions.Count == 0 || selectedSeasons.Count == 0 ||
                    selectedLengths.Count == 0 || selectedDurations.Count == 0 ||
                    selectedDifficulties.Count == 0)
                {
                    await ShowAlert("Error", "Please select at least one option in each category");
                    return;
                }

                var trip = new Trip
                {
                    Name = TripName.Trim(),
                    Regions = selectedRegions,
                    Seasons = selectedSeasons,
                    TrailLengthRanges = selectedLengths,
                    DurationRanges = selectedDurations,
                    HasWater = HasWater,
                    DifficultyLevels = selectedDifficulties
                };

                await _tripRepository.AddTripAsync(trip);
                await ShowAlert("Success", $"Trip \"{trip.Name}\" saved successfully!");

                TripName = string.Empty;
                HasWater = false;
                foreach (var opt in RegionOptions) opt.IsSelected = false;
                foreach (var opt in SeasonOptions) opt.IsSelected = false;
                foreach (var opt in TrailLengthOptions) opt.IsSelected = false;
                foreach (var opt in DurationOptions) opt.IsSelected = false;
                foreach (var opt in DifficultyOptions) opt.IsSelected = false;
            }
            catch (Exception ex)
            {
                await ShowAlert("Error", ex.Message);
            }
            finally
            {
                _isSaving = false;
            }
        }

        private async Task ShowAlert(string title, string message)
        {
            var page = Application.Current?.Windows[0].Page;
            if (page != null)
                await page.DisplayAlert(title, message, "OK");
        }
    }

    public class SelectableOption : ViewModelBase
    {
        private bool _isSelected;

        public string Name { get; }

        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }

        public SelectableOption(string name)
        {
            Name = name;
        }
    }
}
