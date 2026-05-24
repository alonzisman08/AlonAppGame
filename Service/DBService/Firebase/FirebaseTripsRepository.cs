using AlonAppGame.Models;
using Firebase.Database;
using Firebase.Database.Query;

namespace AlonAppGame.Service.DBService.Firebase
{
    public class FirebaseTripsRepository : FirebaseRealtimeService, ITripRepository
    {
        private readonly IAppLogger _logger;

        public FirebaseTripsRepository(IAppLogger logger)
        {
            _logger = logger;
        }

        public async Task AddTripAsync(Trip trip)
        {
            try
            {
                await _firebaseClient
                    .Child("trips")
                    .PostAsync(trip);

                _logger.LogDebug($"Trip {trip.Name} added successfully");
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"AddTrip failed: {ex.Message}");
                throw new Exception("Add trip failed!");
            }
        }

        public async Task<List<Trip>> GetTripsAsync()
        {
            try
            {
                var trips = await _firebaseClient
                    .Child("trips")
                    .OnceAsync<Trip>();

                return trips.Select(t =>
                {
                    t.Object.Uid = t.Key;
                    return t.Object;
                }).ToList();
            }
            catch (FirebaseException ex)
            {
                _logger.LogDebug($"GetTrips failed: {ex.Message}");
                return new List<Trip>();
            }
        }

        public async Task<Trip?> GetTripByIdAsync(string tripUid)
        {
            try
            {
                var trip = await _firebaseClient
                    .Child("trips")
                    .Child(tripUid)
                    .OnceSingleAsync<Trip>();

                if (trip != null)
                    trip.Uid = tripUid;

                return trip;
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"GetTripById failed: {ex.Message}");
                return null;
            }
        }

        public async Task UpdateTripAsync(Trip trip)
        {
            try
            {
                await _firebaseClient
                    .Child("trips")
                    .Child(trip.Uid)
                    .PutAsync(new Trip()
                    {
                        Name = trip.Name,
                        Regions = trip.Regions,
                        Seasons = trip.Seasons,
                        TrailLengthRanges = trip.TrailLengthRanges,
                        DurationRanges = trip.DurationRanges,
                        HasWater = trip.HasWater,
                        DifficultyLevels = trip.DifficultyLevels
                    });

                _logger.LogDebug($"Trip {trip.Name} updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"UpdateTrip failed: {ex.Message}");
                throw new Exception("Update trip failed!");
            }
        }

        public async Task DeleteTripAsync(Trip trip)
        {
            try
            {
                await _firebaseClient
                    .Child("trips")
                    .Child(trip.Uid)
                    .DeleteAsync();

                _logger.LogDebug($"Trip {trip.Name} deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"DeleteTrip failed: {ex.Message}");
                throw new Exception("Delete trip failed!");
            }
        }

        public async Task SaveTripForUserAsync(string userUid, string tripUid)
        {
            try
            {
                await _firebaseClient
                    .Child("users")
                    .Child(userUid)
                    .Child("savedTrips")
                    .Child(tripUid)
                    .PutAsync(true);

                _logger.LogDebug($"Trip {tripUid} saved for user {userUid}");
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"SaveTripForUser failed: {ex.Message}");
                throw new Exception("Save trip failed!");
            }
        }

        public async Task<List<string>> GetSavedTripIdsAsync(string userUid)
        {
            try
            {
                var saved = await _firebaseClient
                    .Child("users")
                    .Child(userUid)
                    .Child("savedTrips")
                    .OnceAsync<bool>();

                return saved.Select(s => s.Key).ToList();
            }
            catch (FirebaseException ex)
            {
                _logger.LogDebug($"GetSavedTripIds failed: {ex.Message}");
                return new List<string>();
            }
        }

        public async Task RemoveSavedTripAsync(string userUid, string tripUid)
        {
            try
            {
                await _firebaseClient
                    .Child("users")
                    .Child(userUid)
                    .Child("savedTrips")
                    .Child(tripUid)
                    .DeleteAsync();

                _logger.LogDebug($"Trip {tripUid} removed for user {userUid}");
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"RemoveSavedTrip failed: {ex.Message}");
                throw new Exception("Remove trip failed!");
            }
        }
    }
}
