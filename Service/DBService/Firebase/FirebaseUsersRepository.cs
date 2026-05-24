using AlonAppGame.Models;
using Firebase.Database;
using Firebase.Database.Query;

namespace AlonAppGame.Service.DBService.Firebase
{
    public class FirebaseUsersRepository : FirebaseRealtimeService, IAppUserRepository
    {
        private readonly IAuthService _authService;
        private readonly IAppLogger _logger;

        public FirebaseUsersRepository(IAuthService authService, IAppLogger logger)
        {
            _authService = authService;
            _logger = logger;
        }

        public async Task<AppUser> SignInAsync(string userEmail, string userPassword)
        {
            try
            {
                string userId = await _authService.SignIn(userEmail, userPassword);
                AppUser appUser = await GetUserByIdAsync(userId);
                appUser.Uid = userId;
                _logger.LogDebug($"FirebaseUsersRepository {userEmail} SignIn successfully");
                return appUser;
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"FirebaseUsersRepository SignIn failed: {ex.Message}");
                throw new Exception(ex.Message);
            }
        }

        public async Task<string> CreateAsync(AppUser appUser)
        {
            try
            {
                string userId = await _authService.CreateAuth(appUser.UserEmail!, appUser.UserPassword!);
                appUser.Uid = userId;
                await RegisterAppUser(appUser);
                _logger.LogDebug($"FirebaseUsersRepository {appUser.UserEmail} SignUp successfully");
                return userId;
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"FirebaseUsersRepository SignUp failed: {ex.Message}");
                throw new Exception(ex.Message);
            }
        }

        public async Task DeleteAsync(AppUser appUser)
        {
            try
            {
                // 1. Delete user data from Realtime Database
                await _firebaseClient
                    .Child("users")
                    .Child(appUser.Uid)
                    .DeleteAsync();

                _logger.LogDebug($"FirebaseUsersRepository Delete user {appUser.UserEmail} successfully");
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"FirebaseUsersRepository Delete user {appUser.UserEmail} failed: {ex.Message}");
                throw new Exception("Delete user failed!");
            }
        }

        public async Task<AppUser> GetUserByIdAsync(string userId)
        {
            try
            {
                var user = await _firebaseClient
                    .Child("users")
                    .Child(userId)
                    .OnceSingleAsync<AppUser>();

                if (user != null)
                    user.Uid = userId;

                return user;
            }
            catch (FirebaseException ex)
            {
                string errorMessage;
                if (ex.Message.Contains("401") || ex.Message.Contains("Permission denied"))
                    errorMessage = "GetUserByIdAsync failed: Permission denied!";
                else if (ex.Message.Contains("404"))
                    errorMessage = "GetUserByIdAsync failed: Wrong db path!";
                else
                    errorMessage = "GetUserByIdAsync failed: Unknown error!";

                _logger.LogDebug($"FirebaseUsersRepository {errorMessage}");
                throw new Exception(errorMessage);
            }
            catch (Exception ex)
            {
                throw new Exception($"GetUserByIdAsync failed! {ex.Message}");
            }
        }

        public async Task UpdateAsync(AppUser appUser)
        {
            try
            {
                await _firebaseClient
                    .Child("users")
                    .Child(appUser.Uid)
                    .PatchAsync(new
                    {
                        FirstName = appUser.FirstName,
                        LastName = appUser.LastName,
                        UMobile = appUser.UMobile
                    });

                _logger.LogDebug($"Update user {appUser.UserEmail} details successfully");
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"Error updating user details: {ex.Message}");
                throw new Exception("Update failed!");
            }
        }

        public async Task RegisterAppUser(AppUser appUser)
        {
            try
            {
                await _firebaseClient
                    .Child("users")
                    .Child(appUser.Uid)
                    .PutAsync(new AppUser()
                    {
                        Uid = appUser.Uid,
                        FirstName = appUser.FirstName,
                        LastName = appUser.LastName,
                        UserEmail = appUser.UserEmail,
                        UMobile = appUser.UMobile,
                        RegDate = appUser.RegDate,
                        UBDate = appUser.UBDate,
                        IsAdmin = appUser.IsAdmin
                    });
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"RealTimeDB SignUp failed: {ex.Message}");
                throw new Exception("RealTimeDB add new user failed");
            }
        }

        public async Task SetToAdmin(string userId)
        {
            try
            {
                await _firebaseClient
                    .Child("users")
                    .Child(userId)
                    .PatchAsync(new { IsAdmin = true });

                _logger.LogDebug("User admin status updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"Error updating field: {ex.Message}");
                throw new Exception("SetToAdmin failed!");
            }
        }

        public async Task<List<AppUser>> GetAllUserAsync()
        {
            try
            {
                var users = await _firebaseClient
                    .Child("users")
                    .OnceAsync<AppUser>();

                return users.Select(u =>
                {
                    u.Object.Uid = u.Key;
                    return u.Object;
                }).ToList();
            }
            catch (FirebaseException ex)
            {
                _logger.LogDebug($"GetAllUsers failed: {ex.Message}");
                return new List<AppUser>();
            }
        }
    }
}
