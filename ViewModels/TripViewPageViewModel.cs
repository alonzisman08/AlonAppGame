using AlonAppGame.Models;
using AlonAppGame.Service;
using System.Windows.Input;

namespace AlonAppGame.ViewModels
{
    [QueryProperty(nameof(ReceivedTrip), "TripToView")]
    public class TripViewPageViewModel : ViewModelBase
    {
        private Trip _receivedTrip;
        private bool _isAlreadySaved;

        public Trip ReceivedTrip
        {
            get => _receivedTrip;
            set
            {
                _receivedTrip = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TripName));
                OnPropertyChanged(nameof(RegionsText));
                OnPropertyChanged(nameof(SeasonsText));
                OnPropertyChanged(nameof(TrailLengthText));
                OnPropertyChanged(nameof(DurationText));
                OnPropertyChanged(nameof(DifficultyText));
                OnPropertyChanged(nameof(WaterText));
                _ = CheckIfSaved();
            }
        }

        public string TripName => ReceivedTrip?.Name ?? "";
        public string RegionsText => ReceivedTrip != null ? string.Join(", ", ReceivedTrip.Regions) : "";
        public string SeasonsText => ReceivedTrip != null ? string.Join(", ", ReceivedTrip.Seasons) : "";
        public string TrailLengthText => ReceivedTrip != null ? string.Join(", ", ReceivedTrip.TrailLengthRanges) : "";
        public string DurationText => ReceivedTrip != null ? string.Join(", ", ReceivedTrip.DurationRanges) : "";
        public string DifficultyText => ReceivedTrip != null ? string.Join(", ", ReceivedTrip.DifficultyLevels) : "";
        public string WaterText => ReceivedTrip != null ? (ReceivedTrip.HasWater ? "Yes" : "No") : "";

        public bool IsAlreadySaved
        {
            get => _isAlreadySaved;
            set { _isAlreadySaved = value; OnPropertyChanged(); OnPropertyChanged(nameof(SaveButtonText)); }
        }

        public string SaveButtonText => IsAlreadySaved ? "Already Saved" : "Add to My Trips";

        public ICommand SaveTripCommand { get; }

        public TripViewPageViewModel()
        {
            SaveTripCommand = new Command(async () => await SaveTrip());
        }

        private async Task CheckIfSaved()
        {
            var currentUser = (App.Current as App)?.CurrentUser;
            if (currentUser?.Uid == null || ReceivedTrip?.Uid == null) return;

            var savedIds = await FirebaseService.Instance.GetSavedTripIdsAsync(currentUser.Uid);
            IsAlreadySaved = savedIds.Contains(ReceivedTrip.Uid);
        }

        private bool _isSaving;

        private async Task SaveTrip()
        {
            if (IsAlreadySaved || _isSaving) return;
            _isSaving = true;

            try
            {
                var currentUser = (App.Current as App)?.CurrentUser;
                if (currentUser?.Uid == null || ReceivedTrip?.Uid == null)
                {
                    await ShowAlert("Error", "User not logged in");
                    return;
                }

                var savedIds = await FirebaseService.Instance.GetSavedTripIdsAsync(currentUser.Uid);
                if (savedIds.Contains(ReceivedTrip.Uid))
                {
                    IsAlreadySaved = true;
                    await ShowAlert("Info", "Trip is already in your list");
                    return;
                }

                await FirebaseService.Instance.SaveTripForUserAsync(currentUser.Uid, ReceivedTrip.Uid);
                IsAlreadySaved = true;
                await ShowAlert("Success", $"\"{ReceivedTrip.Name}\" added to your trips!");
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
}
