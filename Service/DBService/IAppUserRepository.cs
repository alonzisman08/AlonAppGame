using AlonAppGame.Models;

namespace AlonAppGame.Service.DBService
{
    public interface IAppUserRepository
    {
        Task<AppUser> SignInAsync(string userEmail, string userPassword);
        Task<string> CreateAsync(AppUser appUser);
        Task DeleteAsync(AppUser appUser);
        Task<AppUser> GetUserByIdAsync(string userId);
        Task UpdateAsync(AppUser appUser);
        Task SetToAdmin(string userId);
        Task<List<AppUser>> GetAllUserAsync();
    }
}
