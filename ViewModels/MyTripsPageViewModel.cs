using AlonAppGame.Models;
using AlonAppGame.Service.DBService;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace AlonAppGame.ViewModels
{
    public class MyTripsPageViewModel : ViewModelBase
    {
        private ObservableCollection<Trip> _savedTrips = new();
        private Trip? _selectedTrip;

        public ObservableCollection<Trip> SavedTrips
        {
            get => _savedTrips;
            set { _savedTrips = value; OnPropertyChanged(); }
        }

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
                        GoToTripView(_selectedTrip);
                }
            }
        }

        public ICommand RemoveTripCommand { get; }
        public Command LoadTripsCommand { get; }

        private bool _isLoading;

        private readonly ITripRepository _tripRepository;

        public MyTripsPageViewModel(ITripRepository tripRepository)
        {
            _tripRepository = tripRepository;
            RemoveTripCommand = new Command<Trip>(async (trip) => await RemoveTrip(trip));
            LoadTripsCommand = new Command(async () =>
            {
                IsBusy = true;
                await LoadSavedTrips();
                IsBusy = false;
            });
        }

        private async Task LoadSavedTrips()
        {
            if (_isLoading) return;
            _isLoading = true;

            try
            {
                var currentUser = (App.Current as App)?.CurrentUser;
                if (currentUser?.Uid == null) return;

                var savedIds = await _tripRepository.GetSavedTripIdsAsync(currentUser.Uid);

                var trips = new List<Trip>();
                foreach (var tripId in savedIds)
                {
                    var trip = await _tripRepository.GetTripByIdAsync(tripId);
                    if (trip != null)
                        trips.Add(trip);
                }

                SavedTrips.Clear();
                foreach (var trip in trips)
                    SavedTrips.Add(trip);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async Task RemoveTrip(Trip trip)
        {
            var currentUser = (App.Current as App)?.CurrentUser;
            if (currentUser?.Uid == null || trip?.Uid == null) return;

            var page = Application.Current?.Windows[0].Page;
            if (page == null) return;

            bool confirm = await page.DisplayAlert("Remove Trip",
                $"Remove \"{trip.Name}\" from your list?",
                "Remove", "Cancel");

            if (!confirm) return;

            try
            {
                await _tripRepository.RemoveSavedTripAsync(currentUser.Uid, trip.Uid);
                SavedTrips.Remove(trip);
            }
            catch (Exception ex)
            {
                await page.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private async void GoToTripView(Trip trip)
        {
            var navParam = new Dictionary<string, object>
            {
                { "TripToView", trip }
            };
            await Shell.Current.GoToAsync("TripViewPage", navParam);
            SelectedTrip = null;
        }
    }
}
