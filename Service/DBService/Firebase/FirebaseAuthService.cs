using AlonAppGame.Models;
using Firebase.Auth;
using Firebase.Auth.Providers;

namespace AlonAppGame.Service.DBService.Firebase
{
    public class FirebaseAuthService : IAuthService
    {
        private readonly FirebaseAuthClient _authClient;
        private readonly IAppLogger _logger;

        public FirebaseAuthService(IAppLogger logger)
        {
            _logger = logger;

            var config = new FirebaseAuthConfig()
            {
                ApiKey = FirebaseConfig.ApiKey,
                AuthDomain = FirebaseConfig.AuthDomain,
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
            };
            _authClient = new FirebaseAuthClient(config);
        }

        public async Task<string> SignIn(string userEmail, string userPassword)
        {
            try
            {
                await _authClient.SignInWithEmailAndPasswordAsync(userEmail, userPassword);
                return _authClient.User.Info.Uid;
            }
            catch (FirebaseAuthException ex)
            {
                string errorMessage;
                if (ex.Message.Contains("INVALID_LOGIN_CREDENTIALS") ||
                    ex.Message.Contains("INVALID_PASSWORD") ||
                    ex.Message.Contains("EMAIL_NOT_FOUND"))
                {
                    errorMessage = "Incorrect email or password!";
                }
                else
                {
                    errorMessage = "SignIn failed: Unknown error!";
                }

                _logger.LogDebug($"SignIn failed: {userEmail}, {ex.Message}");
                throw new Exception(errorMessage);
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"SignIn failed: {userEmail}, {ex.Message}");
                throw new Exception("SignIn failed!");
            }
        }

        public async Task<string> CreateAuth(string userEmail, string userPassword)
        {
            try
            {
                await _authClient.CreateUserWithEmailAndPasswordAsync(userEmail, userPassword);
                _logger.LogDebug($"Auth user {userEmail} created successfully");
                return _authClient.User.Uid;
            }
            catch (FirebaseAuthException ex)
            {
                string errorMessage = "SignUp failed!";

                if (ex.Message.Contains("INVALID_EMAIL"))
                    errorMessage = "Invalid email address!";
                else if (ex.Message.Contains("EMAIL_EXISTS"))
                    errorMessage = "This email already exists!";
                else if (ex.Message.Contains("WEAK_PASSWORD"))
                    errorMessage = "Weak password! At least 6 characters.";

                _logger.LogDebug($"CreateAuth failed: {ex.Message}");
                throw new Exception(errorMessage);
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"CreateAuth failed: {ex.Message}");
                throw new Exception("SignUp new user failed!");
            }
        }

        public async Task RemoveAuth(string userEmail, string userPassword)
        {
            try
            {
                // 1. Authenticate the user to be deleted
                await _authClient.SignInWithEmailAndPasswordAsync(userEmail, userPassword);
                // 2. Delete the authenticated user
                await _authClient.User.DeleteAsync();

                // 3. Re-authenticate the previously logged-in user
                var currentUser = (App.Current as App)?.CurrentUser;
                if (currentUser?.UserEmail != null && currentUser.UserPassword != null)
                {
                    await _authClient.SignInWithEmailAndPasswordAsync(
                        currentUser.UserEmail, currentUser.UserPassword);
                }

                _logger.LogDebug($"User {userEmail} removed from Auth successfully");
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"Remove user {userEmail} from Auth failed: {ex.Message}");
                throw new Exception("Remove user from Auth failed!");
            }
        }

        public Task SignOut()
        {
            _authClient.SignOut();
            return Task.CompletedTask;
        }
    }
}
