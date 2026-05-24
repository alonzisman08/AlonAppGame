# מימוש הפרויקט

הפרק מחולק לשלושה חלקים על פי דרישת המסמך: **רכיב לוגי**, **רכיב גרפי**, ו**רכיב ניהול הפרויקט**. בכל חלק מתועדות המחלקות הרלוונטיות עם כל תכונותיהן ופעולותיהן. בנוסף, פרק נפרד מוקדש למסד הנתונים — סקירה כללית ופעולות מרכזיות.

---

# חלק א' — רכיב ניהול הפרויקט

קובצי ניהול ותצורה הם הקבצים שמנהלים את האפליקציה כיחידה — הגדרת התלויות, חיבור לשירותים חיצוניים, ניהול מצב גלובלי, וקביעת מסך הפתיחה.

## 1. App (App.xaml.cs)

**תפקיד:** מחלקת היישום הראשית. נקודת הכניסה ל-MAUI, מחזיקה את המשתמש המחובר כמצב גלובלי, וקובעת איזה מסך נפתח ראשון.

**תכונות:**

| תכונה | תחום הכרה | תפקיד |
|--------|-----------|--------|
| `CurrentUser` | public | מחזיק את המשתמש המחובר (`AppUser?`). נגיש מכל מקום באפליקציה דרך `(App.Current as App).CurrentUser` |
| `IsDebugMode` | public | דגל בוליאני. אם true, האפליקציה עוקפת את מסך ההתחברות עם משתמש בדיקה |

**פעולות:**

- **App()** — בנאי. קורא ל-`InitializeComponent()`.
- **CreateWindow(IActivationState)** — נקראת על ידי MAUI ביצירת חלון האפליקציה. אם `IsDebugMode` פעיל, יוצרת משתמש בדיקה ופותחת ישר את AppShell. אחרת מחזירה NavigationPage עם SignInPage שמתקבל מ-DI Container דרך `ServiceHelper`.

## 2. AppShell (AppShell.xaml.cs)

**תפקיד:** Shell הניווט המרכזי. מגדיר את הסרגל העליון, את ה-ShellContents הראשיים, ואת ה-Routes לכל הדפים שניתן לנווט אליהם דינמית.

**תכונות:**
המחלקה עצמה אינה מחזיקה תכונות נתונים — היא קבועה. ה-BindingContext שלה הוא `AppShellViewModel`.

**פעולות:**

- **AppShell()** — בנאי. קורא ל-`InitializeComponent()`, מציב `AppShellViewModel` כ-BindingContext, ורושם את כל ה-Routes הדינמיים: `UsersListPage`, `UserDetailsPage`, `AdminPage`, `AddTripPage`, `QuestionnairePage`, `ResultsPage`, `TripViewPage`, `TripsListPage`, `TripDetailsPage`, `MyTripsPage`.

## 3. AppShellViewModel

**תפקיד:** ה-ViewModel של Shell — מספק את הפקודות לכפתורי הסרגל העליון (Logout, Admin, Home, Account, MyTrips).

**תכונות:**

| תכונה | תחום הכרה | תפקיד |
|--------|-----------|--------|
| `LogoutCommand` | public ICommand | פקודת התנתקות |
| `AccountCommand` | public ICommand | מעבר לעמוד פרטי המשתמש |
| `AdminLoginCommand` | public ICommand | מעבר לעמוד אדמין |
| `HomeCommand` | public ICommand | חזרה לעמוד הבית |
| `TripsListCommand` | public ICommand | מעבר לרשימת הטיולים (אדמין) |
| `MyTripsCommand` | public ICommand | מעבר לרשימה האישית |
| `IsAdmin` | public bool (קריאה) | מחזיר אם המשתמש המחובר הוא אדמין |

**פעולות:**

- **AppShellViewModel()** — בנאי. מאתחל את כל הפקודות.
- **GoToUserDetails()** — שולפת את המשתמש המחובר ומנווטת ל-UserDetailsPage עם המשתמש כפרמטר.
- **OpenAdminLogin()** — מנווטת ל-AdminPage.
- **HomePage()** — מנווטת ל-MainPage.
- **Logout()** — מאפסת את CurrentUser ומחליפה את עמוד החלון ל-NavigationPage עם SignInPage חדש.

## 4. MauiProgram

**תפקיד:** הגדרת ה-Dependency Injection Container. רישום כל המחלקות וה-ViewModels כך ש-MAUI יידע ליצור אותן אוטומטית עם התלויות הנכונות.

**פעולות:**

- **CreateMauiApp()** — מתודה סטטית. רושמת:
  - את היישום: `UseMauiApp<App>()`, `UseMauiCommunityToolkit()`
  - פונטים: OpenSans וגופן Material Symbols
  - שירותים כ-Singleton: `IAppLogger`, `IAuthService`, `IAppUserRepository`, `ITripRepository`, `IAITripService`
  - כל הדפים וה-ViewModels כ-Transient
  - logger ל-debug build

## 5. AppConfig

**תפקיד:** מחלקת קונפיגורציה. מחזיקה את מפתח ה-API של Groq ואת שם המודל.

**תכונות:**

| תכונה | תחום הכרה | תפקיד |
|--------|-----------|--------|
| `GroqApiKey` | public const string | מפתח האימות מול שירות Groq |
| `GroqModel` | public const string | שם מודל ה-AI ("llama-3.3-70b-versatile") |

## 6. FirebaseConfig

**תפקיד:** מחלקת קונפיגורציה לחיבור Firebase.

**תכונות:**

| תכונה | תחום הכרה | תפקיד |
|--------|-----------|--------|
| `ApiKey` | public const string | מפתח Web API של פרויקט Firebase |
| `AuthDomain` | public const string | דומיין האימות של פרויקט Firebase |
| `DatabaseUrl` | public const string | URL של מסד הנתונים Realtime |

---

# חלק ב' — רכיב לוגי

הרכיב הלוגי מורכב משלוש שכבות: **מודלי נתונים (Models)**, **שכבת שירותים (Services)**, ו**ViewModels** (לוגיקת המסכים).

## ב.1 שכבת המודלים

### 7. AppUser

**תפקיד:** מייצג משתמש במערכת.

**תכונות:**

| תכונה | תחום הכרה | סוג | תפקיד |
|--------|-----------|------|--------|
| `Id` | public | int | מזהה פנימי (לא בשימוש בעיקר) |
| `Uid` | public | string? | המזהה הייחודי מ-Firebase (מפתח תחת users/) |
| `FirstName` | public | string? | שם פרטי |
| `LastName` | public | string? | שם משפחה |
| `UserEmail` | public | string? | כתובת מייל |
| `UMobile` | public | string? | מספר טלפון |
| `UserPassword` | public | string? | סיסמה. מסומנת `[JsonIgnore]` — לא נשמרת ב-DB |
| `UBDate` | public | DateTime | תאריך לידה |
| `RegDate` | public | DateTime | תאריך הרשמה |
| `IsAdmin` | public | bool | האם המשתמש הוא מנהל |

**פעולות:** אין — מחלקת נתונים טהורה (POCO).

### 8. Trip

**תפקיד:** מייצג טיול במאגר.

**תכונות:**

| תכונה | תחום הכרה | סוג | תפקיד |
|--------|-----------|------|--------|
| `Uid` | public | string? | מזהה ייחודי מ-Firebase |
| `Name` | public | string? | שם הטיול |
| `Regions` | public | List<string> | אזורים גיאוגרפיים (צפון/מרכז/דרום) |
| `Seasons` | public | List<string> | עונות מתאימות |
| `TrailLengthRanges` | public | List<string> | טווחי אורך המסלול בק"מ |
| `DurationRanges` | public | List<string> | טווחי משך בשעות |
| `HasWater` | public | bool | האם יש מקור מים בדרך |
| `DifficultyLevels` | public | List<string> | רמות קושי |

### 9. UserPreferences

**תפקיד:** מחזיק את בחירות המשתמש בשאלון. נוצר זמנית, לא נשמר ב-DB.

**תכונות:** זהות במבנה ל-Trip (Regions, Seasons, TrailLengthRanges, DurationRanges, HasWater, DifficultyLevels).

### 10. TripMatch

**תפקיד:** עוטף טיול יחד עם אחוז ההתאמה שחושב עבורו.

**תכונות:**

| תכונה | תחום הכרה | סוג | תפקיד |
|--------|-----------|------|--------|
| `Trip` | public | Trip | האובייקט של הטיול |
| `MatchPercent` | public | int | אחוז ההתאמה (0-100) |

---

## ב.2 שכבת השירותים

### 11. IAppLogger (Interface) / LogService

**תפקיד:** ממשק ומימוש ללוגים.

**פעולות (IAppLogger):**
- **LogDebug(string message)** — רושם הודעה רגילה
- **LogError(string message)** — רושם הודעת שגיאה

**LogService:** מימוש שכותב ל-`Debug.WriteLine` עם prefix `[DEBUG]`/`[ERROR]`.

### 12. IAuthService (Interface) / FirebaseAuthService

**תפקיד:** ניהול אימות מול Firebase Authentication.

**פעולות (IAuthService):**
- **SignIn(email, password)** → מחזיר UID
- **CreateAuth(email, password)** → יוצר משתמש חדש, מחזיר UID
- **RemoveAuth(email, password)** → מוחק משתמש מהאימות (דורש אימות מחדש)
- **SignOut()** → התנתקות

**FirebaseAuthService — תכונות:**

| תכונה | תחום הכרה | תפקיד |
|--------|-----------|--------|
| `_authClient` | private readonly | לקוח FirebaseAuthClient |
| `_logger` | private readonly | מצביע ל-IAppLogger |

**FirebaseAuthService — פעולות עיקריות:**

**SignIn(userEmail, userPassword)** — מתחבר ל-Firebase Auth. אם השגיאה היא INVALID_LOGIN_CREDENTIALS / INVALID_PASSWORD / EMAIL_NOT_FOUND, זורק "Incorrect email or password". אחרת זורק "SignIn failed".

```csharp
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
            errorMessage = "Incorrect email or password!";
        else
            errorMessage = "SignIn failed: Unknown error!";

        _logger.LogDebug($"SignIn failed: {userEmail}, {ex.Message}");
        throw new Exception(errorMessage);
    }
}
```

**CreateAuth(userEmail, userPassword)** — יוצר משתמש חדש ב-Auth. תופס שגיאות ספציפיות (INVALID_EMAIL, EMAIL_EXISTS, WEAK_PASSWORD) וזורק הודעות ידידותיות.

**RemoveAuth(userEmail, userPassword)** — תהליך מורכב: מתחבר כמשתמש לפני המחיקה, מוחק אותו, ואז מתחבר חזרה כמשתמש המקורי.

### 13. FirebaseRealtimeService (Base Class)

**תפקיד:** מחלקת בסיס שמחזיקה את החיבור ל-Firebase Realtime Database.

**תכונות:**

| תכונה | תחום הכרה | תפקיד |
|--------|-----------|--------|
| `_firebaseClient` | protected readonly | לקוח FirebaseClient לתקשורת עם ה-DB |

**פעולות:**

- **FirebaseRealtimeService()** — בנאי שמאתחל את הלקוח עם ה-URL מ-FirebaseConfig.
- **Info()** — מחזיר מחרוזת תיאור.

### 14. IAppUserRepository (Interface) / FirebaseUsersRepository

**תפקיד:** ניהול CRUD על משתמשים במסד הנתונים.

**FirebaseUsersRepository יורש מ-FirebaseRealtimeService ומקבל בקונסטרקטור IAuthService ו-IAppLogger.**

**פעולות עיקריות (IAppUserRepository):**

- **SignInAsync(email, password)** — קורא ל-_authService.SignIn ואז שולף את הפרופיל מ-DB:
```csharp
public async Task<AppUser> SignInAsync(string userEmail, string userPassword)
{
    string userId = await _authService.SignIn(userEmail, userPassword);
    AppUser appUser = await GetUserByIdAsync(userId);
    appUser.Uid = userId;
    return appUser;
}
```

- **CreateAsync(AppUser)** — קורא ל-_authService.CreateAuth, מקבל UID, מציב אותו על האובייקט, וקורא ל-RegisterAppUser שכותב ל-DB.

- **DeleteAsync(AppUser)** — מוחק מ-DB דרך `_firebaseClient.Child("users").Child(appUser.Uid).DeleteAsync()`.

- **GetUserByIdAsync(userId)** — שולף משתמש דרך `OnceSingleAsync<AppUser>()`. תופס שגיאות 401 (אין הרשאה) ו-404 (נתיב לא קיים) עם הודעות מותאמות.

- **UpdateAsync(AppUser)** — מעדכן רק את השדות שמותר לשנות (FirstName, LastName, UMobile) באמצעות `PatchAsync` במקום `PutAsync` — לא דורס שדות אחרים.

```csharp
public async Task UpdateAsync(AppUser appUser)
{
    await _firebaseClient
        .Child("users")
        .Child(appUser.Uid)
        .PatchAsync(new {
            FirstName = appUser.FirstName,
            LastName = appUser.LastName,
            UMobile = appUser.UMobile
        });
}
```

- **RegisterAppUser(AppUser)** — כותב את כל פרטי המשתמש החדש ב-DB דרך `PutAsync`.

- **SetToAdmin(userId)** — מעדכן רק את שדה IsAdmin ל-true דרך `PatchAsync`.

- **GetAllUserAsync()** — שולף את כל המשתמשים דרך `OnceAsync<AppUser>()` ומחזיר רשימה.

### 15. ITripRepository (Interface) / FirebaseTripsRepository

**תפקיד:** ניהול CRUD על טיולים ועל רשימות שמורות של משתמשים.

**פעולות (ITripRepository):**

- **AddTripAsync(Trip)** — מוסיף טיול חדש דרך `PostAsync` (Firebase מייצרת מזהה אקראי):
```csharp
public async Task AddTripAsync(Trip trip)
{
    await _firebaseClient.Child("trips").PostAsync(trip);
}
```

- **GetTripsAsync()** — שולף את כל הטיולים.

- **GetTripByIdAsync(tripUid)** — שולף טיול בודד דרך `OnceSingleAsync<Trip>()`.

- **UpdateTripAsync(Trip)** — דורס טיול קיים דרך `PutAsync` עם כל השדות.

- **DeleteTripAsync(Trip)** — מוחק טיול מ-DB.

- **SaveTripForUserAsync(userUid, tripUid)** — שומר מצביע (true) תחת `users/{userUid}/savedTrips/{tripUid}`:
```csharp
public async Task SaveTripForUserAsync(string userUid, string tripUid)
{
    await _firebaseClient
        .Child("users").Child(userUid)
        .Child("savedTrips").Child(tripUid)
        .PutAsync(true);
}
```

- **GetSavedTripIdsAsync(userUid)** — שולף את רשימת מזהי הטיולים השמורים.

- **RemoveSavedTripAsync(userUid, tripUid)** — מסיר מצביע מהרשימה.

### 16. IAITripService (Interface) / GroqTripService

**תפקיד:** שילוב בינה מלאכותית — בקבלת טיול, מייצרת תיאור מפורט באמצעות Groq API.

**פעולות (IAITripService):**

- **GetTripDetailsAsync(Trip)** — בונה פרומפט, שולח ל-Groq, מחזיר טקסט.

**GroqTripService — תכונות:**

| תכונה | תחום הכרה | תפקיד |
|--------|-----------|--------|
| `_httpClient` | private static readonly | HttpClient משותף לכל הקריאות (סטטי לפי המלצת Microsoft) |
| `_logger` | private readonly | לוגר |

**GroqTripService — פעולות:**

- **GetTripDetailsAsync(Trip)** — הפונקציה המרכזית. בונה פרומפט, סדרת JSON, שולחת POST ל-Groq עם Bearer Token, ומחזירה את הטקסט מהתשובה:

```csharp
public async Task<string> GetTripDetailsAsync(Trip trip)
{
    string prompt = BuildPrompt(trip);

    var requestBody = new
    {
        model = AppConfig.GroqModel,
        messages = new[] { new { role = "user", content = prompt } }
    };

    var json = JsonConvert.SerializeObject(requestBody);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    var request = new HttpRequestMessage(HttpMethod.Post,
                  "https://api.groq.com/openai/v1/chat/completions");
    request.Headers.Add("Authorization", $"Bearer {AppConfig.GroqApiKey}");
    request.Content = content;

    var response = await _httpClient.SendAsync(request);
    var responseBody = await response.Content.ReadAsStringAsync();

    if (!response.IsSuccessStatusCode)
        throw new Exception($"AI request failed: {response.StatusCode}");

    dynamic parsed = JsonConvert.DeserializeObject(responseBody)!;
    string text = parsed.choices[0].message.content;
    return text.Trim();
}
```

- **BuildPrompt(Trip)** — בונה את ההוראה למודל. מגדיר תפקיד ("hiking trip expert in Israel"), נתונים מובנים, ומשימה ברורה (תיאור, נקודות עניין, ציוד, זמן, טיפים).

**תרשים זרימה — בקשת AI:**

```
[User opens TripViewPage]
            │
            ▼
[ViewModel calls GetTripDetailsAsync(trip)]
            │
            ▼
[GroqTripService.BuildPrompt(trip)]
            │
            ▼
[Serialize body to JSON]
            │
            ▼
[Create POST request with Bearer header]
            │
            ▼
[_httpClient.SendAsync(request)]
            │
            ▼
   [Response success?]
       /         \
     yes         no
      │           │
      ▼           ▼
[Parse JSON]   [throw Exception]
      │
      ▼
[Return text]
      │
      ▼
[ViewModel sets AIDescription]
      │
      ▼
[UI updates via Binding]
```

---

## ב.3 שכבת ViewModels

### 17. ViewModelBase

**תפקיד:** מחלקת בסיס לכל ה-ViewModels. מממשת `INotifyPropertyChanged` להודעה ל-UI על שינויים.

**תכונות:**

| תכונה | תחום הכרה | תפקיד |
|--------|-----------|--------|
| `IsBusy` | public bool | דגל טעינה (לגלגל רענון) |
| `PropertyChanged` | public event | אירוע הודעה ל-UI |

**פעולות:**

- **OnPropertyChanged(string propertyName)** — מתודה protected שמפעילה את האירוע. נקראת מ-setter של כל תכונה.

### 18. SignInPageViewModel

**תפקיד:** לוגיקת מסך ההתחברות.

**תכונות מרכזיות:** UserName, UserPassword, EntryAsPassword, loginMessage, SignInColor, RememberMeChecked, SignInCommand, GoToSignUpCommand, ShowPasswordCommand.

**פעולות:**

- **SignInPageViewModel(IAppUserRepository)** — בנאי. מקבל את ה-repository דרך DI.
- **SignInButton()** — בודק אימות, שומר את המשתמש ב-CurrentUser, ומחליף לעמוד AppShell:
```csharp
private async void SignInButton()
{
    try
    {
        var user = await _userRepository.SignInAsync(UserName, UserPassword);
        user.UserPassword = UserPassword;  // נשמר בזיכרון בלבד
        (App.Current as App)!.CurrentUser = user;
        Application.Current!.Windows[0].Page = new AppShell();
    }
    catch (Exception)
    {
        loginMessage = "Email or password is incorrect!";
    }
}
```
- **CanSignIn()** — מחזירה אם השדות אינם ריקים.
- **TogglePasswordButton()** — מסתירה/חושפת את הסיסמה.

### 19. SignUpPageViewModel

**תפקיד:** לוגיקת מסך ההרשמה.

**תכונות מרכזיות:** FirstName, LastName, UserEmail, UserPassword, Mobile, EntryAsPassword, SignUpCommand, GoToSignInCommand.

**פעולות:**

- **SignUp()** — בודק את התקינות, יוצר AppUser, קורא ל-`_userRepository.CreateAsync`, מציב את המשתמש ב-CurrentUser ומעבר ל-AppShell. דגל `_isSigningUp` מונע לחיצה כפולה.
- **Validate()** — בודקת שכל השדות תקינים (סיסמה 6+ תווים, נייד 10 ספרות).

### 20. MainPageViewModel

**תפקיד:** לוגיקה של דף הבית — כפתור אחד שמעביר לשאלון.

**תכונות:** `StartQuestionnaireCommand` — פקודה שמנווטת ל-QuestionnairePage.

### 21. QuestionnairePageViewModel

**תפקיד:** ניהול בחירות המשתמש בשאלון.

**תכונות מרכזיות:** RegionOptions, SeasonOptions, TrailLengthOptions, DurationOptions, DifficultyOptions (כולן `ObservableCollection<SelectableOption>`), HasWater, ToggleOptionCommand, FindTripsCommand.

**פעולות:**

- **ToggleOptionCommand** — הופך IsSelected של אופציה שנלחצה.
- **FindTrips()** — אוסף את הבחירות, בודק שיש לפחות בחירה אחת, יוצר UserPreferences, ומנווט ל-ResultsPage:
```csharp
var preferences = new UserPreferences
{
    Regions = selectedRegions,
    Seasons = selectedSeasons,
    ...
};
var navParam = new Dictionary<string, object> { { "UserPreferences", preferences } };
await Shell.Current.GoToAsync("ResultsPage", navParam);
```

### 22. ResultsPageViewModel

**תפקיד:** אלגוריתם ההתאמה. מקבל UserPreferences מ-QuestionnairePage דרך `[QueryProperty]`, מריץ את האלגוריתם, ומציג תוצאות.

**תכונות מרכזיות:** Preferences, Results (`ObservableCollection<TripMatch>`), SelectedResult.

**פעולות עיקריות:**

- **LoadResults()** — הפעולה המרכזית:
```csharp
private async Task LoadResults()
{
    var allTrips = await _tripRepository.GetTripsAsync();

    // פילטר מים
    if (Preferences.HasWater)
        allTrips = allTrips.Where(t => t.HasWater).ToList();

    var matches = new List<TripMatch>();
    foreach (var trip in allTrips)
    {
        int score = CalculateMatch(trip);
        if (score >= 50)
            matches.Add(new TripMatch { Trip = trip, MatchPercent = score });
    }

    matches = matches.OrderByDescending(m => m.MatchPercent).ToList();
    Results.Clear();
    foreach (var m in matches) Results.Add(m);
}
```

- **CalculateMatch(Trip)** — סופר את מספר הקטגוריות שהמשתמש בחר בהן, ואת מספר הקטגוריות שיש בהן חפיפה. מחזיר אחוז.

**תרשים זרימה — אלגוריתם ההתאמה:**

```
[ResultsPage opens with UserPreferences]
            │
            ▼
[GetTripsAsync() — load all trips]
            │
            ▼
   [HasWater required?]
       /         \
     yes         no
      │           │
      ▼           ▼
[Keep only       [Keep all]
 trips w/water]
      └────┬─────┘
           ▼
[For each trip → CalculateMatch:]
           │
           ▼
[totalCategories = count of selected categories]
[matchedCategories = count of overlapping categories]
[score = matched/total × 100]
           │
           ▼
   [score >= 50?]
       /        \
     yes         no
      │           │
      ▼           ▼
[Add to matches] [Skip]
      │
      ▼
[Sort by score descending]
      │
      ▼
[Display in CollectionView]
```

### 23. TripViewPageViewModel

**תפקיד:** מציג פרטי טיול + מטעין תיאור AI + מאפשר שמירה.

**תכונות מרכזיות:** ReceivedTrip, TripName, RegionsText, SeasonsText, ... (מאפיינים מחושבים), AIDescription, IsLoadingAI, HasAIError, IsAlreadySaved, SaveButtonText, SaveTripCommand.

**פעולות עיקריות:**

- **LoadAIDetails()** — קורא ל-AI ומציג תוצאה:
```csharp
private async Task LoadAIDetails()
{
    IsLoadingAI = true;
    try
    {
        AIDescription = await _aiTripService.GetTripDetailsAsync(ReceivedTrip);
    }
    catch
    {
        HasAIError = true;
        AIDescription = "Could not load AI details...";
    }
    finally { IsLoadingAI = false; }
}
```

- **SaveTrip()** — בודק שהטיול לא כבר שמור, ואז קורא ל-`_tripRepository.SaveTripForUserAsync`. דגל `_isSaving` מונע לחיצה כפולה.

- **CheckIfSaved()** — בודק אם הטיול כבר ברשימה האישית של המשתמש.

### 24. MyTripsPageViewModel

**תפקיד:** רשימת הטיולים השמורים של המשתמש המחובר.

**תכונות מרכזיות:** SavedTrips (ObservableCollection<Trip>), SelectedTrip, RemoveTripCommand, LoadTripsCommand.

**פעולות:**

- **LoadSavedTrips()** — שולפת מזהי טיולים שמורים, לכל מזהה שולפת את הטיול המלא. דגל `_isLoading` מונע ריצה כפולה.
- **RemoveTrip(Trip)** — מציגה אישור, מסירה מ-Firebase, מסירה מהתצוגה.

### 25. AdminPageViewModel

**תפקיד:** ניווט ל-3 דפי הניהול.

**תכונות:** GoToUsersListCommand, GoToAddTripCommand, GoToTripsListCommand.

### 26. UsersListPageViewModel

**תפקיד:** רשימת כל המשתמשים + חיפוש.

**תכונות מרכזיות:** AllUsers, SearchText, SelectedUser, SearchCommand, GetAllUsersCommand.

**פעולות:**

- **GetAllUsersCommand** — שולפת את כל המשתמשים מ-Firebase.
- **OnSearch()** — מסננת לפי שם או אימייל.
- **GoToUserDetails(AppUser)** — מנווטת ל-UserDetailsPage עם המשתמש כפרמטר.

### 27. UserDetailsPageViewModel

**תפקיד:** עריכת/מחיקת משתמש (לאדמין או לעצמו).

**תכונות מרכזיות:** ReceivedUser, FirstName, LastName, Email, Mobile, UpdateUserCommand, DeleteUserCommand, IsAdmin.

**פעולות:**

- **UpdateButton_Clicked()** — מעדכן את הפרטים דרך `_userRepository.UpdateAsync`.
- **DeleteButton_Clicked()** — מוחק את המשתמש. אם המוחק הוא המשתמש המחובר, מנתק וחוזר ל-SignInPage. אחרת חוזר אחורה ברשימה.

### 28. AddTripPageViewModel

**תפקיד:** הוספת טיול חדש.

**תכונות מרכזיות:** TripName, HasWater, 5 ObservableCollections של SelectableOption, ToggleOptionCommand, SaveTripCommand.

**פעולות:**

- **SaveTrip()** — בודק תקינות, בונה אובייקט Trip, קורא ל-`_tripRepository.AddTripAsync`, מאפס את הטופס. דגל `_isSaving` מונע לחיצה כפולה.

### 29. TripsListPageViewModel

**תפקיד:** רשימת כל הטיולים + חיפוש.

**תכונות מרכזיות:** AllTrips, SearchText, SelectedTrip, SearchCommand, GetAllTripsCommand.

**פעולות:** דומה ל-UsersListPageViewModel — שליפה, חיפוש, ניווט לעריכה.

### 30. TripDetailsPageViewModel

**תפקיד:** עריכה ומחיקה של טיול.

**תכונות מרכזיות:** ReceivedTrip, TripName, HasWater, 5 ObservableCollections, ToggleOptionCommand, SaveTripCommand, DeleteTripCommand.

**פעולות:**

- **MapTripToProperties()** — ממלא את הטופס מהטיול שהתקבל. מסמן את הבחירות הקיימות בכפתורי Toggle.
- **SaveTrip()** — בונה אובייקט עדכון, קורא ל-`_tripRepository.UpdateTripAsync`.
- **DeleteTrip()** — מציג אישור, מוחק מ-Firebase.

### 31. SelectableOption (Helper class בתוך AddTripPageViewModel)

**תפקיד:** מייצג אופציית בחירה בודדת בכפתורי Toggle.

**תכונות:** `Name` (string), `IsSelected` (bool).

---

# חלק ג' — רכיב גרפי

הרכיב הגרפי מורכב מקבצי **XAML** (תיאור המסכים) ומחלקות **Converters** (המרת ערכים לתצוגה). תיעוד מפורט של המסכים נמצא בפרק הקודם (ארכיטקטורה). כאן מתועדים רק רכיבי העזר.

### 32. BoolToColorConverter (Helper)

**תפקיד:** ממיר bool ל-Color. משמש בכפתורי בחירה — נבחר=טורקיז, לא נבחר=אפור.

**פעולות:**

- **Convert(value, ...)** — מקבל bool, מחזיר `#087e8b` אם true, `#888888` אם false.

```csharp
public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
{
    if (value is bool isSelected && isSelected)
        return Color.FromArgb("#087e8b");
    return Color.FromArgb("#888888");
}
```

### 33. InvertBoolConverter (Helper)

**תפקיד:** הופך bool — משמש להשבתת כפתור "Already Saved" ולהחלפת ספינר טעינה בטקסט.

**פעולות:** Convert — מחזיר !value.

### 34. ServiceHelper (Helper)

**תפקיד:** גישה ל-DI Container במקומות שאי אפשר להזריק דרך constructor (App.xaml.cs, ViewModels שעושים ניווט ידני).

**פעולות:**

- **GetService\<T\>()** — מחזיר instance של T מה-DI:
```csharp
public static T GetService<T>() where T : notnull
    => IPlatformApplication.Current!.Services.GetRequiredService<T>();
```

---

# חלק ד' — מסד הנתונים

## ד.1 סקירת מסד הנתונים

הפרויקט משתמש ב-**Firebase Realtime Database** — מסד נתונים NoSQL מסוג עץ JSON. בניגוד למסדי SQL אין כאן טבלאות עם עמודות מוגדרות, אלא היררכיה דמוית קבצים בתוך תיקיות. כל "צומת" ב-DB יכול להחזיק תכונות פשוטות (string, bool, number) או צמתים יורשים.

**מבנה הנתונים בפרויקט:**

```
alonappgamedb/  (root)
│
├── users/
│   └── {userUid}/
│       ├── Uid:           string
│       ├── FirstName:     string
│       ├── LastName:      string
│       ├── UserEmail:     string
│       ├── UMobile:       string
│       ├── IsAdmin:       bool
│       ├── RegDate:       DateTime (ISO 8601)
│       ├── UBDate:        DateTime
│       └── savedTrips/
│           └── {tripUid}: true   ◄── מצביעים בלבד
│
└── trips/
    └── {tripUid}/
        ├── Name:                string
        ├── Regions:             List<string>
        ├── Seasons:             List<string>
        ├── TrailLengthRanges:   List<string>
        ├── DurationRanges:      List<string>
        ├── HasWater:            bool
        └── DifficultyLevels:    List<string>
```

**עקרון מרכזי:** ב-savedTrips של כל משתמש נשמרים רק **מזהי טיולים** (כמצביעים). פרטי הטיולים נשמרים פעם אחת תחת `trips/`. כך עדכון טיול משתקף אצל כל המשתמשים ששמרו אותו.

**אימות (Firebase Authentication):** מנוהל בנפרד ע"י Firebase. הסיסמאות אינן נמצאות במסד הנתונים — הן מוצפנות אצל Google בנפרד.

## ד.2 פעולות על מסד הנתונים

הפעולות מבוצעות דרך ספריית **FirebaseDatabase.net** (ספריית .NET רשמית של הקהילה ל-Firebase Realtime). המתודה הכללית: `_firebaseClient.Child("path1").Child("path2").<Operation>Async()`.

### פעולות על משתמשים

| פעולה | מתודת ספרייה | תוצאה ב-DB |
|--------|---------------|--------------|
| יצירה | `Child("users").Child(uid).PutAsync(user)` | יוצר/דורס את `users/{uid}` |
| קריאת יחיד | `Child("users").Child(uid).OnceSingleAsync<AppUser>()` | מחזיר אובייקט בודד |
| קריאת כולם | `Child("users").OnceAsync<AppUser>()` | מחזיר אוסף פריטים |
| עדכון חלקי | `Child("users").Child(uid).PatchAsync(new {...})` | מעדכן רק שדות נתונים |
| מחיקה | `Child("users").Child(uid).DeleteAsync()` | מוחק את הצומת |

### פעולות על טיולים

| פעולה | מתודה | תוצאה |
|--------|--------|--------|
| הוספה (מזהה אקראי) | `Child("trips").PostAsync(trip)` | Firebase מייצרת מזהה ויוצרת `trips/{newId}` |
| קריאת יחיד | `Child("trips").Child(tripId).OnceSingleAsync<Trip>()` | מחזיר אובייקט בודד |
| קריאת כולם | `Child("trips").OnceAsync<Trip>()` | מחזיר אוסף |
| עדכון מלא | `Child("trips").Child(tripId).PutAsync(trip)` | דורס את הטיול כולו |
| מחיקה | `Child("trips").Child(tripId).DeleteAsync()` | מוחק את הצומת |

### פעולות על רשימת טיולים שמורים

| פעולה | מתודה | תוצאה |
|--------|--------|--------|
| הוספה | `Child("users").Child(uid).Child("savedTrips").Child(tripId).PutAsync(true)` | יוצר `users/{uid}/savedTrips/{tripId} = true` |
| קריאה | `Child("users").Child(uid).Child("savedTrips").OnceAsync<bool>()` | מחזיר אוסף של זוגות {tripId, true} |
| מחיקה | `Child("users").Child(uid).Child("savedTrips").Child(tripId).DeleteAsync()` | מסיר את המצביע |

### תקשורת ברמה הטכנית

מאחורי הקלעים, כל קריאת ספרייה מתורגמת ל-**HTTP REST request** ל-Firebase. למשל קריאה לטיול תהפוך ל:

```
GET https://alonappgamedb-default-rtdb.../trips/{tripUid}.json
```

עבור שאילתות עם אימות (כשמוגדרות חוקי גישה), נוסף Token של Firebase Auth בכותרת ה-HTTP. בפרויקט הזה כללי הגישה הוגדרו לפיתוח כפתוחים — לכן אין צורך ב-Token בכל בקשה.

### יתרונות וחסרונות של Firebase Realtime DB

**יתרונות:**
- ללא צורך לנהל שרת פיזי
- סנכרון אוטומטי בין מכשירים
- שילוב עם Firebase Authentication
- מעקב שינויים בזמן אמת (לא בשימוש בפרויקט הזה אבל זמין)
- חינמי בקנה מידה קטן

**חסרונות:**
- אין שאילתות מורכבות (אין JOIN, אין GROUP BY)
- צריך להחזיק את לוגיקת ההצלבה בצד הלקוח (כמו אצלנו — שולפים את כל הטיולים ומסננים בקוד)
- אין סכמה — שגיאות בכתיבה (למשל שדה חסר) לא מתגלות במסד הנתונים אלא רק כשמנסים לקרוא ולעבד

---

**סוף פרק המימוש**
