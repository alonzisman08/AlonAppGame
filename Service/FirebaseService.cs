using AlonAppGame.Models;
using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;
using Firebase.Database.Query;

namespace AlonAppGame.Service
{
    // מחליף את DBMokup: מתחבר ל-Firebase Authentication + Realtime Database.
    // שימוש: FirebaseService.Instance.SignInAsync(...) וכו'.
    public class FirebaseService
    {
        private static FirebaseService? _instance;
        public static FirebaseService Instance => _instance ??= new FirebaseService();

        private readonly FirebaseAuthClient _auth;
        private readonly FirebaseClient _db;

        public FirebaseService()
        {
            _auth = new FirebaseAuthClient(new FirebaseAuthConfig
            {
                ApiKey = FirebaseConfig.ApiKey,
                AuthDomain = FirebaseConfig.AuthDomain,
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
            });

            _db = new FirebaseClient(FirebaseConfig.DatabaseUrl);
        }

        // הרשמה: יוצר משתמש ב-Authentication ושומר את הפרופיל ב-Realtime Database
        public async Task<AppUser> SignUpAsync(AppUser user)
        {
            var credential = await _auth.CreateUserWithEmailAndPasswordAsync(
                user.UserEmail, user.UserPassword, $"{user.FirstName} {user.LastName}".Trim());

            user.Uid = credential.User.Uid;
            await _db.Child("users").Child(user.Uid).PutAsync(user);
            return user;
        }

        // התחברות: מאמת מול Authentication ואז טוען את הפרופיל מה-Database
        public async Task<AppUser?> SignInAsync(string email, string password)
        {
            var credential = await _auth.SignInWithEmailAndPasswordAsync(email, password);
            string uid = credential.User.Uid;

            var profile = await _db.Child("users").Child(uid).OnceSingleAsync<AppUser>();
            if (profile != null)
                profile.Uid = uid;

            return profile;
        }

        // כל המשתמשים (לעמוד רשימת המשתמשים / האדמין)
        public async Task<List<AppUser>> GetUsersAsync()
        {
            var items = await _db.Child("users").OnceAsync<AppUser>();
            return items.Select(i =>
            {
                i.Object.Uid = i.Key;
                return i.Object;
            }).ToList();
        }

        private static readonly HttpClient _httpClient = new HttpClient();

        public async Task UpdateUserAsync(AppUser user)
        {
            if (string.IsNullOrEmpty(user.Uid))
                throw new Exception("לא ניתן לעדכן — מזהה המשתמש (Uid) חסר.");

            // 1. עדכון הפרופיל ב-Realtime Database
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(user);
            var url = $"{FirebaseConfig.DatabaseUrl}users/{user.Uid}.json";
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Firebase error: {response.StatusCode} — {error}");
            }

            // הערה: שינוי אימייל ב-Authentication דורש אימות מייל מצד Firebase
            // ולכן האימייל מתעדכן רק ב-Database. להתחברות — יש להשתמש באימייל המקורי.
        }

        public async Task DeleteUserAsync(AppUser user)
        {
            if (string.IsNullOrEmpty(user.Uid)) return;
            await _db.Child("users").Child(user.Uid).DeleteAsync();
        }

        // ===== טיולים =====

        // הוספת טיול חדש ל-Database (למנהלים)
        public async Task AddTripAsync(Trip trip)
        {
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(trip);
            var url = $"{FirebaseConfig.DatabaseUrl}trips.json";
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"שגיאה בהוספת טיול: {error}");
            }
        }

        // שליפת כל הטיולים מה-Database
        public async Task<List<Trip>> GetTripsAsync()
        {
            var url = $"{FirebaseConfig.DatabaseUrl}trips.json";
            var response = await _httpClient.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrEmpty(body) || body == "null")
                return new List<Trip>();

            var dict = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, Trip>>(body);
            if (dict == null) return new List<Trip>();

            return dict.Select(kv =>
            {
                kv.Value.Uid = kv.Key;
                return kv.Value;
            }).ToList();
        }

        public async Task UpdateTripAsync(Trip trip)
        {
            if (string.IsNullOrEmpty(trip.Uid))
                throw new Exception("Cannot update — trip Uid is missing.");

            var json = Newtonsoft.Json.JsonConvert.SerializeObject(trip);
            var url = $"{FirebaseConfig.DatabaseUrl}trips/{trip.Uid}.json";
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Firebase error: {response.StatusCode} — {error}");
            }
        }

        public async Task DeleteTripAsync(Trip trip)
        {
            if (string.IsNullOrEmpty(trip.Uid)) return;

            var url = $"{FirebaseConfig.DatabaseUrl}trips/{trip.Uid}.json";
            var response = await _httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"שגיאה במחיקת טיול: {error}");
            }
        }
        public async Task SaveTripForUserAsync(string userUid, string tripUid)
        {
            var url = $"{FirebaseConfig.DatabaseUrl}users/{userUid}/savedTrips/{tripUid}.json";
            var content = new StringContent("true", System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Firebase error: {response.StatusCode} — {error}");
            }
        }

        public async Task<List<string>> GetSavedTripIdsAsync(string userUid)
        {
            var url = $"{FirebaseConfig.DatabaseUrl}users/{userUid}/savedTrips.json";
            var response = await _httpClient.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrEmpty(body) || body == "null")
                return new List<string>();

            var dict = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, bool>>(body);
            return dict?.Keys.ToList() ?? new List<string>();
        }

        public async Task<Trip?> GetTripByIdAsync(string tripUid)
        {
            var url = $"{FirebaseConfig.DatabaseUrl}trips/{tripUid}.json";
            var response = await _httpClient.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrEmpty(body) || body == "null")
                return null;

            var trip = Newtonsoft.Json.JsonConvert.DeserializeObject<Trip>(body);
            if (trip != null)
                trip.Uid = tripUid;
            return trip;
        }

        public async Task RemoveSavedTripAsync(string userUid, string tripUid)
        {
            var url = $"{FirebaseConfig.DatabaseUrl}users/{userUid}/savedTrips/{tripUid}.json";
            var response = await _httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Firebase error: {response.StatusCode} — {error}");
            }
        }
    }
}
