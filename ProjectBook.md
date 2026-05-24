# ספר פרויקט — AlonAppGame

אפליקציית המלצות לטיולים בישראל עם אלגוריתם התאמה ושילוב בינה מלאכותית

תלמיד: אלון זיסמן
מקצוע: הנדסת תוכנה — תכנות בסביבת סמארטפון (883589)

---

## תוכן עניינים

1. מבוא
2. ארכיטקטורה
3. מימוש
4. מדריך משתמש
5. רפלקציה אישית
6. ביבליוגרפיה
7. נספחים

---

# 1. מבוא

## 1.1 רקע

ישראל היא מדינה עשירה במסלולי טיול — מהר חרמון בצפון ועד מכתש רמון בדרום, יערות, נחלים, פסגות וחופים. עבור משתמש שרוצה לצאת לטיול, האתגר הוא לא חוסר באפשרויות אלא העודף שלהן: איך לבחור את הטיול **המתאים** ביום מסוים, לרמת הניסיון שלי, למספר השעות שיש לי, לעונה ולסוג הנוף שאני אוהב?

האפליקציה **AlonAppGame** נועדה לפתור את הבעיה הזו. המשתמש ממלא שאלון קצר על העדפותיו, האפליקציה מריצה אלגוריתם התאמה מול מאגר טיולים, מציגה את הטיולים שהכי תואמים לבחירותיו, ועבור כל טיול שנבחר מספקת תיאור מפורט שנוצר באמצעות בינה מלאכותית.

## 1.2 קהל יעד

האפליקציה מיועדת לשלוש קבוצות:

- **מטיילים מתחילים** — שרוצים להכיר מסלולים ברמת קושי שמתאימה להם, בלי לסכן את עצמם במסלול קשה מדי.
- **מטיילים מנוסים** — שמחפשים מסלול אתגרי בעונה ספציפית או באזור מסוים שעוד לא ביקרו בו.
- **משפחות** — שצריכות לסנן לפי משך הטיול, מקור מים זמין ורמת קושי מתאימה לילדים.

בנוסף — קיים תפקיד **מנהל** באפליקציה: משתמש בעל הרשאות מוגברות שיכול להוסיף טיולים חדשים, לערוך טיולים קיימים, ולנהל את רשימת המשתמשים.

## 1.3 תהליך המחקר ובחירת הטכנולוגיות

בתחילת הפרויקט בדקתי מספר אפשרויות לכל החלטה טכנולוגית מרכזית:

### בחירת פלטפורמת הפיתוח
שקלתי שלוש אפשרויות: **Native Android (Kotlin)**, **React Native**, ו-**.NET MAUI**.
בחרתי ב-.NET MAUI מהסיבות הבאות:
- שפת C# מוכרת לי מהלימודים
- מאפשר לבנות אפליקציה אחת לכל הפלטפורמות (Windows, Android, iOS, macOS)
- תמיכה רחבה במיקרוסופט וקהילה גדולה

### בחירת מסד הנתונים
שקלתי **SQLite מקומי**, **Firebase Realtime Database**, ו-**Firebase Firestore**.
בחרתי ב-Firebase Realtime Database כי:
- מאפשר סנכרון בין מכשירים ומשתמשים (משתמש שמשנה במכשיר אחד רואה את השינוי בכל מכשיר)
- כולל מערכת אימות (Authentication) משולבת ומאובטחת
- תוכנית חינמית נדיבה מספיק לפרויקט סטודנט

### בחילת ספקית הבינה המלאכותית
במהלך הפרויקט ניסיתי שלוש ספקיות:
1. **Anthropic Claude** — איכותי אך דורש כרטיס אשראי
2. **Google Gemini** — חינמי אך דורש אימות גיל 18+
3. **Groq (Llama 3.3)** — חינמי לחלוטין, מהיר במיוחד, ללא דרישות

בסופו של דבר בחרתי ב-Groq בזכות המהירות (תשובה ממוצעת מתחת לשנייה), העלות החינמית, ותאימות מלאה לפורמט OpenAI הסטנדרטי.

## 1.4 האתגרים המרכזיים

במהלך פיתוח הפרויקט נתקלתי במספר אתגרים משמעותיים:

1. **חיבור לקוח-שרת אסינכרוני** — הבנת async/await ב-C# והעברת נתונים בלי להקפיא את ממשק המשתמש.
2. **באג בספריית Firebase** — בשלב מסוים גיליתי שמתודת PutAsync של הספרייה לא שמרה נתונים בלי לזרוק שגיאה (כשל בשקט). פתרתי זאת בעקיפה דרך HttpClient REST, ואחר כך, אחרי ריפקטור עמוק, חזרתי לשימוש בספרייה אחרי שתיקנתי את אופן הקריאה.
3. **תכנון אלגוריתם ההתאמה** — הגדרת אופן החישוב של אחוז התאמה בין העדפות משתמש לבין טיול, כולל טיפול במים כפילטר ולא כקטגוריה ניקודית.
4. **ריפקטור ארכיטקטוני** — מעבר מאובייקט יחיד (Singleton) למבנה מודולרי עם ממשקים והזרקת תלות. ריפקטור זה דרש שינוי בכל ה-ViewModels אבל הפך את הקוד נקי יותר וקל יותר לתחזוקה.
5. **שילוב AI ראשון** — קריאות HTTP, JSON, Bearer Token, הנדסת פרומפט.

---

# 2. ארכיטקטורה

## 2.1 דפוס תכנון: MVVM

האפליקציה בנויה לפי דפוס **Model-View-ViewModel (MVVM)** — דפוס סטנדרטי לאפליקציות .NET MAUI:

- **Model** — מחלקות נתונים טהורות (AppUser, Trip, UserPreferences, TripMatch)
- **View** — קבצי XAML שמתארים את ממשק המשתמש
- **ViewModel** — מחלקות C# שמכילות את הלוגיקה והמצב של כל מסך

החיבור בין View ל-ViewModel נעשה דרך **Data Binding**: ה-XAML "מקשיב" למאפיינים ב-ViewModel, וכשהם משתנים ה-UI מתעדכן אוטומטית. זה מאפשר הפרדה מלאה בין העיצוב לבין הלוגיקה.

## 2.2 דפוס משלים: Dependency Injection + Repository Pattern

בשלב מתקדם של הפרויקט עשיתי ריפקטור והוספתי שתי תוספות אדריכליות:

1. **Repository Pattern** — הפעולות מול Firebase ומול AI מקובצות במחלקות נפרדות (Repositories) שמופרדות לפי תחום: משתמשים, טיולים, AI.
2. **Dependency Injection (DI)** — כל ViewModel מקבל את ה-repositories שהוא צריך דרך ה-constructor שלו, במקום ליצור אותם בעצמו. המקור: ה-DI container של MAUI שמוגדר במחלקת MauiProgram.

יתרון מרכזי שראיתי בפועל: כשהחלפתי את ספקית ה-AI שלוש פעמים (Anthropic → Gemini → Groq), כל החלפה דרשה שינוי **בקובץ אחד בלבד** וב**שורה אחת ברישום**. שאר הקוד לא נגע.

## 2.3 רשימת המסכים

האפליקציה כוללת 13 מסכים:

| # | מסך | תפקיד |
|---|------|--------|
| 1 | SignInPage | התחברות משתמש קיים |
| 2 | SignUpPage | רישום משתמש חדש |
| 3 | MainPage | דף הבית — כפתור פתיחה לשאלון |
| 4 | QuestionnairePage | שאלון העדפות (6 קטגוריות) |
| 5 | ResultsPage | תוצאות מהאלגוריתם, ממוין לפי התאמה |
| 6 | TripViewPage | פרטי טיול מלאים + AI + שמירה |
| 7 | MyTripsPage | רשימת הטיולים שהמשתמש שמר |
| 8 | UserDetailsPage | עריכת פרטי משתמש |
| 9 | AdminPage | תפריט אדמין (3 כפתורים) |
| 10 | UsersListPage | רשימת כל המשתמשים (לאדמין) |
| 11 | AddTripPage | הוספת טיול חדש (לאדמין) |
| 12 | TripsListPage | רשימת כל הטיולים (לאדמין) |
| 13 | TripDetailsPage | עריכה/מחיקה של טיול (לאדמין) |

## 2.4 תרשים היררכיה — Shell ו-Navigation

```
                          ┌──────────────────────┐
                          │      App Start       │
                          └───────────┬──────────┘
                                      ▼
                       ┌──────────────┐  link   ┌──────────────┐
                       │  SignInPage  │◄───────►│  SignUpPage  │
                       └──────┬───────┘         └──────┬───────┘
                              │ login                  │ register
                              └────────────┬───────────┘
                                           ▼
   ╔════════════════════════════════════════════════════════════════════════╗
   ║                              AppShell                                  ║
   ║   TitleView:  Logout │ Admin* │ Home │ Account │ My Trips              ║
   ║   (* visible only if IsAdmin)                                          ║
   ╚═╤══════════╤═══════════╤════════════╤═════════════════╤══════════════╤═╝
     │          │           │            │                 │              │
   Logout    Admin*       Home         Account          My Trips      (default)
     │          │           │            │                 │              │
     ▼          ▼           ▼            ▼                 ▼              ▼
   SignIn   AdminPage   MainPage    UserDetails        MyTripsPage    MainPage
                │           │
                │           ▼
                │       Questionnaire → Results → TripView (+AI)
                │
                └─► UsersList / AddTrip / TripsList / TripDetails
```

## 2.5 תרשים מחלקות (UML פשוט)

### מחלקות נתונים (Models)

```
┌──────────────────────────┐    ┌────────────────────────┐
│       AppUser            │    │         Trip           │
├──────────────────────────┤    ├────────────────────────┤
│ + Uid: string?           │    │ + Uid: string?         │
│ + FirstName: string?     │    │ + Name: string?        │
│ + LastName: string?      │    │ + Regions: List<string>│
│ + UserEmail: string?     │    │ + Seasons: List<string>│
│ + UMobile: string?       │    │ + TrailLengthRanges:   │
│ + UserPassword: string?  │    │   List<string>         │
│   [JsonIgnore]           │    │ + DurationRanges:      │
│ + IsAdmin: bool          │    │   List<string>         │
│ + RegDate: DateTime      │    │ + HasWater: bool       │
│ + UBDate: DateTime       │    │ + DifficultyLevels:    │
└──────────────────────────┘    │   List<string>         │
                                └────────────────────────┘

┌────────────────────────┐    ┌──────────────────────┐
│   UserPreferences      │    │      TripMatch       │
├────────────────────────┤    ├──────────────────────┤
│ + Regions: List<string>│    │ + Trip: Trip         │
│ + Seasons: List<string>│    │ + MatchPercent: int  │
│ + TrailLengthRanges    │    └──────────────────────┘
│ + DurationRanges       │
│ + HasWater: bool       │
│ + DifficultyLevels     │
└────────────────────────┘
```

### שכבת השירותים (Services)

```
   <<interface>>            <<interface>>            <<interface>>
   IAuthService             IAppUserRepository       ITripRepository
   ─────────────────        ────────────────────     ──────────────────────
   + SignIn(email,pass)     + SignInAsync(...)       + AddTripAsync(Trip)
   + CreateAuth(email,pass) + CreateAsync(AppUser)   + GetTripsAsync()
   + RemoveAuth(...)        + GetAllUserAsync()      + GetTripByIdAsync(id)
   + SignOut()              + GetUserByIdAsync(id)   + UpdateTripAsync(Trip)
        △                   + UpdateAsync(AppUser)   + DeleteTripAsync(Trip)
        │                   + DeleteAsync(AppUser)   + SaveTripForUserAsync(...)
   implemented by           + SetToAdmin(id)         + GetSavedTripIdsAsync(uid)
        │                       △                    + RemoveSavedTripAsync(...)
        ▼                       │                         △
   FirebaseAuthService     implemented by                 │
        ↓                       ▼                    implemented by
   Firebase Auth API     FirebaseUsersRepository          ▼
                              ↓                      FirebaseTripsRepository
                         Firebase RTDB /users/            ↓
                                                    Firebase RTDB /trips/
                                                          + /users/{uid}/savedTrips


   <<interface>>           <<interface>>
   IAITripService          IAppLogger
   ─────────────────────   ──────────────────
   + GetTripDetailsAsync   + LogDebug(msg)
        △                  + LogError(msg)
        │                       △
   implemented by               │
        ▼                  implemented by
   GroqTripService              ▼
        ↓                  LogService
   Groq API                     ↓
   (Llama 3.3 70B)         Debug.WriteLine
```

## 2.6 מבנה הנתונים ב-Firebase

```
alonappgamedb/  (root)
│
├── users/
│   └── {userUid}/
│       ├── Uid:           "..."
│       ├── FirstName:     "Alon"
│       ├── UserEmail:     "..."
│       ├── IsAdmin:       false
│       ├── ...
│       └── savedTrips/
│           ├── {tripUid_A}: true   ◄── pointer בלבד
│           └── {tripUid_B}: true
│
└── trips/
    └── {tripUid}/
        ├── Name:                "Tavor River"
        ├── Regions:             ["South"]
        ├── Seasons:             ["Summer", "Spring"]
        ├── TrailLengthRanges:   ["5-10 km"]
        ├── DurationRanges:      ["3-5 Hours"]
        ├── HasWater:            true
        └── DifficultyLevels:    ["Medium"]
```

**הערה חשובה על המבנה:** ב-savedTrips של כל משתמש נשמרים רק **מזהי הטיולים** (מצביעים), לא פרטי הטיולים. כך, אם אדמין מעדכן טיול, השינוי משתקף אוטומטית אצל כל המשתמשים ששמרו אותו.

---

# 3. מימוש

## 3.1 הפרדת רכיבים

המימוש שלי מפריד בבירור בין שלושה רכיבים:

- **רכיב לוגי** — תיקיית `ViewModels/` (לוגיקת ביניים), `Service/` (תקשורת ושירותים), `Models/` (מבני נתונים)
- **רכיב גרפי** — תיקיית `Views/` (קבצי XAML)
- **רכיב ניהול פרויקט** — קבצי .csproj, MauiProgram.cs, App.xaml.cs

## 3.2 שכבת הנתונים (Models)

### מחלקת `AppUser`
מייצגת משתמש במערכת. כוללת `Uid` (המזהה מ-Firebase Authentication) ושאר השדות הפרסונליים. הסיסמה מסומנת ב-`[JsonIgnore]` כדי שלא תיכתב למסד הנתונים — Firebase Authentication מטפל בה בנפרד באופן מאובטח.

### מחלקת `Trip`
מייצגת טיול. בעלת רשימות (`List<string>`) במקום מחרוזות יחידות לאזורים, עונות, אורכים וכו', כי כל טיול יכול להתאים לכמה אופציות (לדוגמה: מסלול שאפשר לעשות גם בקיץ וגם באביב).

### מחלקת `UserPreferences`
זהה במבנה ל-Trip — מכילה את בחירות המשתמש מהשאלון, מועברת ל-ResultsPage לחישוב ההתאמה.

### מחלקת `TripMatch`
עוטף טיול יחד עם אחוז ההתאמה (`int MatchPercent`). משמשת לתצוגה בדף התוצאות.

## 3.3 שכבת השירותים (Services)

שכבה זו עברה ריפקטור משמעותי במהלך הפרויקט — מ-Singleton יחיד למבנה מודולרי עם ממשקים.

### Firebase Authentication

הקובץ `FirebaseAuthService.cs` מטפל בכל ההיבטים של אימות:
- **SignIn(email, password)** — מתחבר ומחזיר את ה-Uid של המשתמש
- **CreateAuth(email, password)** — יוצר משתמש חדש ב-Auth
- **RemoveAuth** — מוחק משתמש מ-Auth (דורש אימות מחדש בגלל מגבלות Firebase)

טיפול שגיאות מפורש: המתודות מפענחות את קודי השגיאה של Firebase (INVALID_LOGIN_CREDENTIALS, EMAIL_EXISTS, WEAK_PASSWORD) ומחזירות הודעות ידידותיות למשתמש באנגלית.

### Firebase Realtime Database — משתמשים

הקובץ `FirebaseUsersRepository.cs` יורש מ-`FirebaseRealtimeService` (שמכיל את החיבור ל-DB) ומממש את `IAppUserRepository`. הוא משתמש בשיטות הספרייה של FirebaseDatabase.net:
- `OnceSingleAsync<AppUser>()` לקריאת משתמש בודד
- `OnceAsync<AppUser>()` לקריאת כל המשתמשים
- `PutAsync()` ליצירת/דריסת אובייקט
- `PatchAsync()` לעדכון חלקי של שדות (חסכוני יותר מ-Put)
- `DeleteAsync()` למחיקה

הבחירה ב-PatchAsync לעדכון המשתמש (במקום PutAsync) חשובה — היא שולחת רק את השדות שהשתנו (FirstName, LastName, UMobile) ולא דורסת שדות אחרים כמו IsAdmin או savedTrips.

### Firebase Realtime Database — טיולים

הקובץ `FirebaseTripsRepository.cs` מטפל בטיולים ובמשפט "savedTrips" של כל משתמש. הפונקציות:
- `AddTripAsync(Trip)` — מוסיף טיול חדש (PostAsync — Firebase מייצר מזהה אקראי)
- `GetTripsAsync()` — מחזיר את כל הטיולים
- `UpdateTripAsync(Trip)` / `DeleteTripAsync(Trip)` — עריכה/מחיקה
- `SaveTripForUserAsync(userUid, tripUid)` — מוסיף לרשימה האישית
- `GetSavedTripIdsAsync(userUid)` — מחזיר רשימת מזהי טיולים שמורים
- `RemoveSavedTripAsync` — הסרה מהרשימה

### שירות בינה מלאכותית

הקובץ `GroqTripService.cs` מממש את `IAITripService` — ממשק בעל מתודה אחת: `GetTripDetailsAsync(Trip)`. הוא:

1. בונה פרומפט מפרטי הטיול (שם, אזור, עונה, אורך, משך, מים, קושי)
2. עוטף אותו ב-JSON בפורמט OpenAI (כי Groq תואם לפורמט הזה)
3. שולח POST ל-`https://api.groq.com/openai/v1/chat/completions` עם:
   - Header: `Authorization: Bearer {key}`
   - Body: `{ "model": "llama-3.3-70b-versatile", "messages": [...] }`
4. ממתין לתשובה ומחלץ את הטקסט מהנתיב `choices[0].message.content`

הפרומפט נכתב בהקפדה (Prompt Engineering): מגדיר תפקיד ("hiking trip expert in Israel"), מספק נתונים, נותן משימה ברורה (תיאור, נקודות עניין, ציוד, זמן מומלץ, טיפים), וקובע אילוצים (אנגלית, מתחת ל-250 מילים, בלי markdown).

## 3.4 שכבת ה-ViewModels

כל מסך מקבל ViewModel ייעודי. אדגים שני מסכים מרכזיים:

### ResultsPageViewModel — אלגוריתם ההתאמה

זהו לב האפליקציה. בקבלת UserPreferences מהשאלון, מורצת המתודה `LoadResults()`:

```csharp
private async Task LoadResults()
{
    var allTrips = await _tripRepository.GetTripsAsync();

    // שלב 1: פילטר מים — אם המשתמש דרש מקור מים,
    // טיולים בלי מים נפסלים לחלוטין
    if (Preferences.HasWater)
        allTrips = allTrips.Where(t => t.HasWater).ToList();

    // שלב 2: חישוב ציון לכל טיול
    var matches = new List<TripMatch>();
    foreach (var trip in allTrips)
    {
        int score = CalculateMatch(trip);
        if (score >= 50)
            matches.Add(new TripMatch { Trip = trip, MatchPercent = score });
    }

    // שלב 3: מיון מהגבוה לנמוך
    matches = matches.OrderByDescending(m => m.MatchPercent).ToList();

    Results.Clear();
    foreach (var m in matches)
        Results.Add(m);
}
```

המתודה `CalculateMatch` סופרת את מספר הקטגוריות שהמשתמש בחר בהן, ואת מספר הקטגוריות שיש בהן חפיפה עם הטיול. הציון = (התאמות / קטגוריות שנבדקו) × 100. **חשוב:** רק קטגוריות שהמשתמש בחר בהן נספרות — אם לא בחר שום עונה, העונה לא משפיעה על הציון.

### TripViewPageViewModel — שילוב AI

ה-ViewModel מקבל שני שירותים דרך ה-constructor:
```csharp
public TripViewPageViewModel(ITripRepository tripRepository, IAITripService aiTripService)
{
    _tripRepository = tripRepository;
    _aiTripService = aiTripService;
    ...
}
```

ברגע שמתקבל הטיול (דרך `[QueryProperty]`), מופעלת `LoadAIDetails()`:
```csharp
private async Task LoadAIDetails()
{
    IsLoadingAI = true;
    try
    {
        AIDescription = await _aiTripService.GetTripDetailsAsync(ReceivedTrip);
    }
    catch (Exception)
    {
        HasAIError = true;
        AIDescription = "Could not load AI details...";
    }
    finally
    {
        IsLoadingAI = false;
    }
}
```

ה-UI מקשיב לתכונות `IsLoadingAI`, `AIDescription` ו-`HasAIError` ומציג ספינר טעינה, את הטקסט, או הודעת שגיאה בהתאמה.

## 3.5 שכבת ה-Views (XAML)

כל מסך הוא קובץ `.xaml` שמתאר את העיצוב. עקרונות מרכזיים:

- **Binding** — כל אלמנט שמציג מידע מחובר לתכונה ב-ViewModel דרך `{Binding PropertyName}`
- **Converters** — לוגיקת המרה פשוטה ב-UI: `BoolToColorConverter` (true=ירוק/false=אפור לכפתורי בחירה), `InvertBoolConverter` (להשבתת כפתור "Already Saved")
- **CollectionView** — להצגת רשימות (טיולים, משתמשים, אופציות בחירה)
- **DataTemplate** — מגדיר את העיצוב של פריט יחיד ברשימה

## 3.6 רישום שירותים ב-DI Container

ה-`MauiProgram.cs` הוא המקום שבו כל השירותים נרשמים:

```csharp
builder.Services.AddSingleton<IAppLogger, LogService>();
builder.Services.AddSingleton<IAuthService, FirebaseAuthService>();
builder.Services.AddSingleton<IAppUserRepository, FirebaseUsersRepository>();
builder.Services.AddSingleton<ITripRepository, FirebaseTripsRepository>();
builder.Services.AddSingleton<IAITripService, GroqTripService>();
```

`AddSingleton` — מופע יחיד באפליקציה (חוסך יצירה חוזרת של HttpClient וחיבורי Firebase).

לכל דף יש רישום נפרד:
```csharp
builder.Services.AddTransient<MainPage>();
builder.Services.AddTransient<MainPageViewModel>();
```

`AddTransient` — מופע חדש בכל בקשה (כל ניווט יוצר ViewModel חדש).

---

# 4. מדריך משתמש

## 4.1 דרישות מערכת

האפליקציה פותחה ב-.NET MAUI ופועלת על:
- **Windows 10/11** (גרסה 10.0.17763.0 ומעלה)
- **Android** (API 21 ומעלה — אנדרואיד 5.0 Lollipop ומעלה)
- **iOS** (15.0 ומעלה)
- **macOS** (macCatalyst 15.0 ומעלה)

נדרש חיבור אינטרנט פעיל לשימוש בכל פיצ'רי האפליקציה (חיבור ל-Firebase ול-Groq).

## 4.2 התקנה

1. הורד את חבילת ההתקנה המתאימה לפלטפורמה
2. במחשב Windows: הפעל את ההתקנה. במכשיר Android: התקן את קובץ ה-APK (אפשר שתצטרך לאשר "מקורות לא ידועים")
3. הפעל את האפליקציה לאחר ההתקנה

## 4.3 שימוש בסיסי (משתמש רגיל)

### צעד 1 — רישום או התחברות
- בפתיחה הראשונה תופיע מסך התחברות. אם אין לך חשבון, לחץ "Sign Up" ומלא את הטופס: שם פרטי, שם משפחה, אימייל, סיסמה (לפחות 6 תווים), טלפון (10 ספרות).
- בפתיחות הבאות תוכל להתחבר באמצעות האימייל והסיסמה.

### צעד 2 — דף הבית
לאחר ההתחברות תגיע לדף הבית עם כפתור "Start Questionnaire". לחיצה על הכפתור מעבירה לדף השאלון.

### צעד 3 — מילוי השאלון
תופיעו 6 קטגוריות:
- **Region** — אזור בארץ (North/Center/South)
- **Season** — עונה (Summer/Winter/Spring/Autumn/All Year)
- **Trail Length** — אורך המסלול (0-5 km / 5-10 km / 10-20 km / 20+ km)
- **Duration** — משך הטיול (1-3 / 3-5 / 5-8 / Full Day+)
- **Difficulty** — רמת קושי (Easy/Medium/Hard/Expert)
- **Water Source?** — האם דרוש מקור מים (כן/לא)

ניתן לבחור כמה אופציות בכל קטגוריה. אין חובה לבחור בכל הקטגוריות — קטגוריות ריקות לא ייכללו בחישוב ההתאמה.

### צעד 4 — תוצאות
לחיצה על "Find Trips" מציגה את הטיולים המתאימים, ממוינים לפי אחוז התאמה. רק טיולים עם 50% ומעלה מוצגים.

### צעד 5 — צפייה בטיול
לחיצה על טיול פותחת את דף הפרטים: פרטים בסיסיים (אזור, עונה, אורך וכו'), ותחתיהם תיאור מפורט שמתקבל מבינה מלאכותית (יופיע אחרי שניות ספורות). ניתן ללחוץ "Add to My Trips" כדי לשמור את הטיול לרשימה האישית.

### צעד 6 — הטיולים שלי
דרך כפתור "My Trips" בסרגל העליון אפשר לראות את כל הטיולים השמורים, לחזור לכל אחד מהם, או למחוק אותם מהרשימה.

## 4.4 שימוש מנהל (Admin)

משתמשים שמסומנים כאדמין (`IsAdmin: true` ב-Firebase) רואים בסרגל העליון כפתור נוסף "Admin". לחיצה עליו פותחת את דף הניהול עם שלושה כפתורים:

- **Users List** — צפייה, חיפוש ועריכה של כל המשתמשים
- **Add New Trip** — הוספת טיול חדש למסד הנתונים
- **Trips List** — עריכה ומחיקה של טיולים קיימים

---

# 5. רפלקציה אישית

הפרויקט הזה היה האתגר הטכני המשמעותי ביותר שלקחתי על עצמי עד היום. לקח לי זמן רב להבין את כל הרכיבים — לא רק לכתוב קוד, אלא לחבר בין מספר טכנולוגיות שונות: .NET MAUI לצד הלקוח, Firebase לשרת ולאימות, Groq ל-AI, ולוודא שכולן מדברות אחת עם השנייה.

**מה למדתי:**

ראשית, **חשיבות של ארכיטקטורה טובה**. הגרסה הראשונה שלי השתמשה במחלקה אחת גדולה (`FirebaseService`) עם כל הפונקציות לכל הצרכים. זה עבד, אבל ככל שהפרויקט גדל הקוד הפך מסובך לתחזוקה. בריפקטור פיצלתי את המחלקה לפי תחומים (משתמשים, טיולים, AI, אימות) והוספתי ממשקים והזרקת תלות. הקוד הפך נקי בהרבה, ובהמשך כשרציתי להחליף ספקית AI עשיתי זאת בקלות.

שנית, **חשיבות של הבנת השגיאות**. הבאג של PutAsync שלא שמר נתונים בלי לזרוק שגיאה היה שיעור קשה אבל חשוב — לפעמים הקוד "לא עובד" בלי שום הודעה. לא די להריץ ולקוות; צריך לבדוק את הפלט, לאמת מול ה-Firebase Console, ולהשתמש בלוגים.

שלישית, **שמדריך מפורט שווה את ההשקעה**. בכתיבת הפרומפט ל-AI גיליתי שהבדל קטן בניסוח (להוסיף "respond in English" או "no markdown") משנה לחלוטין את האיכות והשימושיות של התשובה.

**ההצלחות שאני גאה בהן:**
- אלגוריתם ההתאמה — מקבל החלטה מורכבת על בסיס בחירות מרובות בכל קטגוריה
- שילוב ה-AI — שירות מודרני ומרשים מתשתית קטנה יחסית
- הריפקטור — להבין שהיה צריך לפצל את `FirebaseService` ולעשות זאת בהדרגה בלי לשבור את האפליקציה

**הקשיים:**
- הבנה ראשונית של async/await — לקח לי זמן להבין מתי משתמשים ב-`await` ומתי לא, ולמה שכחה של await יכולה לגרום לבאגים שקטים
- ניהול תלות בין מסכים — איך מעבירים אובייקט מטיול אחד ל-TripViewPage עם השאלון? למדתי על `[QueryProperty]` ו-Shell navigation
- הגבלות גיל ב-Gemini — אילצו אותי לחזור אחורה ולהחליף ספקית. בסוף זה הוכיח את הערך של הארכיטקטורה שבניתי

**מה הייתי משפר אם היה לי עוד זמן:**
- כתיבת בדיקות אוטומטיות (Unit Tests) לאלגוריתם ההתאמה
- הוספת קאשינג של תוצאות ה-AI — היום כל לחיצה על טיול שולחת בקשה חדשה. הייתי שומר את התשובה ב-Firebase כדי לחסוך זמן ובקשות
- שיפור עיצוב הצבעים וניסוח טקסטים בעברית במקום באנגלית
- מסך חיפוש מתקדם יותר עם פילטרים נוספים

---

# 6. ביבליוגרפיה

- Microsoft. (2024). *.NET Multi-platform App UI (.NET MAUI) documentation*. Retrieved from https://learn.microsoft.com/en-us/dotnet/maui/
- Google. (2024). *Firebase Realtime Database documentation*. Retrieved from https://firebase.google.com/docs/database
- Google. (2024). *Firebase Authentication documentation*. Retrieved from https://firebase.google.com/docs/auth
- Groq. (2024). *Groq API documentation*. Retrieved from https://console.groq.com/docs
- Meta AI. (2024). *Llama 3 technical paper*. Retrieved from https://ai.meta.com/research/publications/the-llama-3-herd-of-models/
- Microsoft. (2024). *Dependency injection guidelines for .NET*. Retrieved from https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection
- Microsoft. (2024). *MVVM pattern overview*. Retrieved from https://learn.microsoft.com/en-us/dotnet/architecture/maui/mvvm
- FirebaseDatabase.net library. *NuGet package documentation*. Retrieved from https://www.nuget.org/packages/FirebaseDatabase.net/

---

# 7. נספחים

## נספח א — מילון מושגים טכניים

**MVVM (Model-View-ViewModel)** — דפוס תכנון לאפליקציות עם ממשק משתמש. מפריד בין הנתונים (Model), העיצוב (View) והלוגיקה (ViewModel).

**Data Binding** — מנגנון ב-MAUI שמחבר בין רכיב ב-XAML למאפיין ב-ViewModel. שינוי במאפיין מתעדכן אוטומטית במסך.

**Dependency Injection (DI)** — דפוס שבו אובייקט מקבל את התלויות שלו מבחוץ (דרך ה-constructor) במקום ליצור אותן בעצמו. מאפשר החלפת מימושים בקלות.

**Interface (ממשק)** — חוזה שמגדיר אילו מתודות חייבות להתקיים, בלי לממש אותן. מאפשר לכתוב קוד שעובד מול חוזה ולא מול מימוש קונקרטי.

**Repository Pattern** — דפוס שבו כל גישה למסד נתונים עוברת דרך מחלקה ייעודית (Repository). מסתיר את פרטי המסד מהשאר הקוד.

**REST API** — סטנדרט לתקשורת בין שרת ללקוח דרך HTTP. השרת חושף נקודות קצה (URLs), הלקוח שולח בקשות (GET/POST/PUT/DELETE) ומקבל תשובות (לרוב בפורמט JSON).

**JSON (JavaScript Object Notation)** — פורמט טקסט לייצוג מבני נתונים. הפך לתקן עולמי לתקשורת בין שרתים ולקוחות.

**async/await** — מנגנון ב-C# שמאפשר להריץ פעולות איטיות (רשת, דיסק) בלי להקפיא את הממשק. `async` מסמן פונקציה אסינכרונית, `await` ממתין לתוצאה בלי לחסום את התהליך.

**Firebase Authentication** — שירות של Google לניהול משתמשים: רישום, התחברות, שכחתי סיסמה. שומר סיסמאות בהאש בטוח.

**Firebase Realtime Database** — מסד נתונים בענן בפורמט עץ JSON. תומך בסנכרון בזמן אמת בין מכשירים.

**LLM (Large Language Model)** — מודל בינה מלאכותית גדול שאומן על כמויות עצומות של טקסט ויכול לייצר טקסט בתגובה לקלט (פרומפט). דוגמאות: GPT-4, Claude, Llama, Gemini.

**Bearer Token** — שיטת אימות שבה הלקוח שולח מפתח (Token) בכותרת HTTP. השרת בודק שהמפתח תקף.

**Prompt Engineering** — אומנות כתיבת הוראות (פרומפטים) ל-LLM כך שיחזיר תוצאה איכותית ועקבית.

## נספח ב — מבנה תיקיות הפרויקט

```
AlonAppGame/
├── App.xaml(.cs)             ← נקודת כניסה ראשית, מחזיק CurrentUser
├── AppShell.xaml(.cs)        ← Shell וניווט, סרגל עליון
├── MauiProgram.cs            ← רישום שירותים ב-DI
├── AlonAppGame.csproj        ← הגדרות פרויקט
│
├── Models/
│   ├── AppUser.cs
│   ├── Trip.cs
│   ├── UserPreferences.cs
│   └── TripMatch.cs
│
├── Service/
│   ├── AppConfig.cs          ← מפתחות API
│   ├── IAppLogger.cs
│   ├── LogService.cs
│   ├── FirebaseConfig.cs
│   ├── AI/
│   │   ├── IAITripService.cs
│   │   └── GroqTripService.cs
│   └── DBService/
│       ├── IAppUserRepository.cs
│       ├── ITripRepository.cs
│       └── Firebase/
│           ├── IAuthService.cs
│           ├── FirebaseAuthService.cs
│           ├── FirebaseRealtimeService.cs
│           ├── FirebaseUsersRepository.cs
│           └── FirebaseTripsRepository.cs
│
├── ViewModels/
│   ├── ViewModelBase.cs       ← אבן בסיס עם INotifyPropertyChanged
│   ├── SignInPageViewModel.cs
│   ├── SignUpPageViewModel.cs
│   ├── MainPageViewModel.cs
│   ├── QuestionnairePageViewModel.cs
│   ├── ResultsPageViewModel.cs
│   ├── TripViewPageViewModel.cs
│   ├── MyTripsPageViewModel.cs
│   ├── UsersListPageViewModel.cs
│   ├── UserDetailsViewModel.cs
│   ├── AdminPageViewModel.cs
│   ├── AddTripPageViewModel.cs
│   ├── TripsListPageViewModel.cs
│   ├── TripDetailsPageViewModel.cs
│   └── AppShellViewModel.cs
│
├── Views/
│   └── *.xaml (+ .xaml.cs)    ← כל המסכים
│
├── Helper/
│   ├── BoolToColorConverter.cs
│   ├── InvertBoolConverter.cs
│   └── ServiceHelper.cs       ← פותר דפים מ-DI עבור ניווט ידני
│
└── Resources/
    ├── Fonts/
    ├── Images/
    └── Styles/
```

## נספח ג — חבילות NuGet בשימוש

| חבילה | גרסה | תפקיד |
|--------|-------|--------|
| Microsoft.Maui.Controls | $(MauiVersion) | מסגרת .NET MAUI |
| CommunityToolkit.Maui | 10.0.0 | רכיבי UI נוספים |
| FirebaseAuthentication.net | 4.1.0 | חיבור ל-Firebase Auth |
| FirebaseDatabase.net | 5.0.0 | חיבור ל-Realtime DB |
| Newtonsoft.Json | 13.0.4 | סיריאליזציה של JSON |
| Microsoft.Extensions.Logging.Debug | 9.0.5 | לוגים בדיבאג |

## נספח ד — קוד מקור

הקוד המלא של הפרויקט מצורף לספר הזה. הקבצים המרכזיים מובאים כאן עם הסבר.

הקוד כתוב ב-C# ומופץ תחת המבנה הסטנדרטי של פרויקט .NET MAUI. הערות בקוד מציינות את תפקיד כל מתודה. הערות מסוג Javadoc / XML doc-comments מובלעות בלוגיקה הכללית של הקוד ובשמות המתודות הברורים (לדוגמה `GetSavedTripIdsAsync` — שמו מסביר את מטרתו).

---

**סוף ספר הפרויקט**
