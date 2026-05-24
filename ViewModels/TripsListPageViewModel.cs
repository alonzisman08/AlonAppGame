using AlonAppGame.Models;
using AlonAppGame.Service.DBService;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace AlonAppGame.ViewModels
{
    public class TripsListPageViewModel : ViewModelBase
    {
        private string? _searchText;
        private ObservableCollection<Trip> _allTrips;
        private Trip? _selectedTrip;

        public Trip? SelectedTrip
        {
            get => _selectedTrip;
            set
            {
                if (_selectedTrip != value)
                {
                    _selectedTrip = value;
                    OnPropertyChanged();
                    if (_selectedTrip != null)
                        GoToTripDetails(_selectedTrip);
                }
            }
        }

        public string? SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                    ClearFilterCommand?.ChangeCanExecute();
                }
            }
        }

        public ObservableCollection<Trip> AllTrips
        {
            get => _allTrips;
            set
            {
                if (_allTrips != value)
                {
                    _allTrips = value;
                    OnPropertyChanged();
                }
            }
        }

        public Command? SearchCommand { get; }
        public Command? ClearFilterCommand { get; }

        public Command? GetAllTripsCommand
        {
            get
            {
                return new Command(async () =>
                {
                    IsBusy = true;
                    var tripsFromDb = await _tripRepository.GetTripsAsync();
                    AllTrips.Clear();
                    if (tripsFromDb != null)
                    {
                        foreach (var trip in tripsFromDb)
                            AllTrips.Add(trip);
                    }
                    IsBusy = false;
                });
            }
        }

        private readonly ITripRepository _tripRepository;

        public TripsListPageViewModel(ITripRepository tripRepository)
        {
            _tripRepository = tripRepository;
            AllTrips = new();
            SearchCommand = new Command(async () => await OnSearch());
            ClearFilterCommand = new Command(ClearFilter, () => string.IsNullOrEmpty(SearchText));
        }

        private void ClearFilter()
        {
            SearchText = string.Empty;
            GetAllTripsCommand?.Execute(null);
        }

        private async Task OnSearch()
        {
            var allTrips = await _tripRepository.GetTripsAsync();
            AllTrips.Clear();

            if (string.IsNullOrWhiteSpace(SearchText))
            {
                foreach (var trip in allTrips)
                    AllTrips.Add(trip);
            }
            else
            {
                var filtered = allTrips.Where(t =>
                    t.Name != null && t.Name.ToLower().Contains(SearchText.ToLower()));

                foreach (var trip in filtered)
                    AllTrips.Add(trip);
            }
        }

        private async void GoToTripDetails(Trip trip)
        {
            var navParam = new Dictionary<string, object>
            {
                { "TripToEdit", trip }
            };
            await Shell.Current.GoToAsync("TripDetailsPage", navParam);
            SelectedTrip = null;
        }
    }
}
