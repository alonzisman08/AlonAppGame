using AlonAppGame.Models;
using AlonAppGame.Service.DBService;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace AlonAppGame.ViewModels
{
    [QueryProperty(nameof(ReceivedTrip), "TripToEdit")]
    public class TripDetailsPageViewModel : ViewModelBase
    {
        private Trip _receivedTrip;
        private string? _tripName;
        private bool _hasWater;
        private bool _isSaving;

        public Trip ReceivedTrip
        {
            get => _receivedTrip;
            set
            {
                if (_receivedTrip != value)
                {
                    _receivedTrip = value;
                    OnPropertyChanged();
                    MapTripToProperties();
                }
            }
        }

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
        public ICommand DeleteTripCommand { get; }

        private readonly ITripRepository _tripRepository;

        public TripDetailsPageViewModel(ITripRepository tripRepository)
        {
            _tripRepository = tripRepository;

            ToggleOptionCommand = new Command<SelectableOption>(option =>
            {
                option.IsSelected = !option.IsSelected;
            });

            SaveTripCommand = new Command(async () => await SaveTrip());
            DeleteTripCommand = new Command(async () => await DeleteTrip());
        }

        private void MapTripToProperties()
        {
            if (ReceivedTrip == null) return;

            TripName = ReceivedTrip.Name;
            HasWater = ReceivedTrip.HasWater;

            SetSelections(RegionOptions, ReceivedTrip.Regions);
            SetSelections(SeasonOptions, ReceivedTrip.Seasons);
            SetSelections(TrailLengthOptions, ReceivedTrip.TrailLengthRanges);
            SetSelections(DurationOptions, ReceivedTrip.DurationRanges);
            SetSelections(DifficultyOptions, ReceivedTrip.DifficultyLevels);
        }

        private void SetSelections(ObservableCollection<SelectableOption> options, List<string> selected)
        {
            foreach (var opt in options)
                opt.IsSelected = selected != null && selected.Contains(opt.Name);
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

                ReceivedTrip.Name = TripName.Trim();
                ReceivedTrip.Regions = selectedRegions;
                ReceivedTrip.Seasons = selectedSeasons;
                ReceivedTrip.TrailLengthRanges = selectedLengths;
                ReceivedTrip.DurationRanges = selectedDurations;
                ReceivedTrip.HasWater = HasWater;
                ReceivedTrip.DifficultyLevels = selectedDifficulties;

                await _tripRepository.UpdateTripAsync(ReceivedTrip);
                await ShowAlert("Success", $"Trip \"{ReceivedTrip.Name}\" updated successfully!");
                await Shell.Current.GoToAsync("..");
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

        private async Task DeleteTrip()
        {
            var page = Application.Current?.Windows[0].Page;
            if (page == null) return;

            bool confirm = await page.DisplayAlert("Delete Trip",
                $"Are you sure you want to delete \"{ReceivedTrip?.Name}\"?",
                "Delete", "Cancel");

            if (!confirm) return;

            try
            {
                await _tripRepository.DeleteTripAsync(ReceivedTrip!);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await ShowAlert("Error", ex.Message);
            }
        }

        private async Task ShowAlert(string title, string message)
        {
            var page = Application.Current?.Windows[0].Page;
            if (page != null)
                await page.DisplayAlert(title, message, "OK");
        }
    }
}
