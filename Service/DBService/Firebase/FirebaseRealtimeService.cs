using Firebase.Database;

namespace AlonAppGame.Service.DBService.Firebase
{
    public class FirebaseRealtimeService
    {
        protected readonly FirebaseClient _firebaseClient;

        public FirebaseRealtimeService()
        {
            _firebaseClient = new FirebaseClient(FirebaseConfig.DatabaseUrl);
        }

        public string Info()
        {
            return "Type: Google Firebase RealTime Database client";
        }
    }
}
