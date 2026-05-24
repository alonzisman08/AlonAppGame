namespace AlonAppGame.Service.DBService.Firebase
{
    public interface IAuthService
    {
        Task<string> SignIn(string userEmail, string userPassword);
        Task<string> CreateAuth(string email, string password);
        Task RemoveAuth(string email, string password);
        Task SignOut();
    }
}
