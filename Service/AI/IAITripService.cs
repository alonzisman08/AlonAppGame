using AlonAppGame.Models;

namespace AlonAppGame.Service.AI
{
    public interface IAITripService
    {
        Task<string> GetTripDetailsAsync(Trip trip);
    }
}
