using AlonAppGame.Models;

namespace AlonAppGame.Service.DBService
{
    public interface ITripRepository
    {
        Task AddTripAsync(Trip trip);
        Task<List<Trip>> GetTripsAsync();
        Task<Trip?> GetTripByIdAsync(string tripUid);
        Task UpdateTripAsync(Trip trip);
        Task DeleteTripAsync(Trip trip);
        Task SaveTripForUserAsync(string userUid, string tripUid);
        Task<List<string>> GetSavedTripIdsAsync(string userUid);
        Task RemoveSavedTripAsync(string userUid, string tripUid);
    }
}
