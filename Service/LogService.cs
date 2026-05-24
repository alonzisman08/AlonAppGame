using System.Diagnostics;

namespace AlonAppGame.Service
{
    public class LogService : IAppLogger
    {
        public void LogDebug(string message)
        {
            Debug.WriteLine($"[DEBUG] {message}");
        }

        public void LogError(string message)
        {
            Debug.WriteLine($"[ERROR] {message}");
        }
    }
}
