using AlonAppGame.Models;
using AlonAppGame.Service.AI;
using AlonAppGame.Service.DBService;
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
                _ = LoadAIDetails();
            }
        }

        private string _aiDescription = "";
        public string AIDescription
        {
            get => _aiDescription;
            set { _aiDescription = value; OnPropertyChanged(); }
        }

        private bool _isLoadingAI;
        public bool IsLoadingAI
        {
            get => _isLoadingAI;
            set { _isLoadingAI = value; OnPropertyChanged(); }
        }

        private bool _hasAIError;
        public bool HasAIError
        {
            get => _hasAIError;
            set { _hasAIError = value; OnPropertyChanged(); }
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

        private readonly ITripRepository _tripRepository;
        private readonly IAITripService _aiTripService;

        public TripViewPageViewModel(ITripRepository tripRepository, IAITripService aiTripService)
        {
            _tripRepository = tripRepository;
            _aiTripService = aiTripService;
            SaveTripCommand = new Command(async () => await SaveTrip());
        }

        private async Task LoadAIDetails()
        {
            if (ReceivedTrip == null) return;

            IsLoadingAI = true;
            HasAIError = false;
            AIDescription = "";

            try
            {
                var text = await _aiTripService.GetTripDetailsAsync(ReceivedTrip);
                AIDescription = text;
            }
            catch (Exception)
            {
                HasAIError = true;
                AIDescription = "Could not load AI details. Check your internet connection and API key.";
            }
            finally
            {
                IsLoadingAI = false;
            }
        }

        private async Task CheckIfSaved()
        {
            var currentUser = (App.Current as App)?.CurrentUser;
            if (currentUser?.Uid == null || ReceivedTrip?.Uid == null) return;

            var savedIds = await _tripRepository.GetSavedTripIdsAsync(currentUser.Uid);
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

                var savedIds = await _tripRepository.GetSavedTripIdsAsync(currentUser.Uid);
                if (savedIds.Contains(ReceivedTrip.Uid))
                {
                    IsAlreadySaved = true;
                    await ShowAlert("Info", "Trip is already in your list");
                    return;
                }

                await _tripRepository.SaveTripForUserAsync(currentUser.Uid, ReceivedTrip.Uid);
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
