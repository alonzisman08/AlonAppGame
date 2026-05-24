using AlonAppGame.Models;
using AlonAppGame.Service.DBService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using AlonAppGame.Views; // כדי להכיר את SignInPage
using AlonAppGame.Helper;


namespace AlonAppGame.ViewModels
{

    [QueryProperty(nameof(ReceivedUser), "UserToUpdate")]
    public partial class UserDetailsPageViewModel : ViewModelBase
    {
        private AppUser _receivedUser;
        public AppUser ReceivedUser
        {
            get => _receivedUser;
            set
            {
                if (_receivedUser != value)
                {
                    _receivedUser = value;
                    OnPropertyChanged();
                    MapUserToProperties();
                }
            }
        }

        #region Edit Properties
        private string _firstName;
        public string FirstName { get => _firstName; set { _firstName = value; OnPropertyChanged(); } }

        private string _lastName;
        public string LastName { get => _lastName; set { _lastName = value; OnPropertyChanged(); } }

        private string _email;
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }

        private string _mobile;
        public string Mobile { get => _mobile; set { _mobile = value; OnPropertyChanged(); } }
        #endregion

        public ICommand UpdateUserCommand { get; }
        public ICommand DeleteUserCommand { get; } // 1. הוספנו את ההכרזה על הפקודה

        private readonly IAppUserRepository _userRepository;

        public UserDetailsPageViewModel(IAppUserRepository userRepository)
        {
            _userRepository = userRepository;
            UpdateUserCommand = new Command(async () => await UpdateButton_Clicked());
            DeleteUserCommand = new Command(async () => await DeleteButton_Clicked()); // 2. חיברנו אותה לפונקציה
        }

        private void MapUserToProperties()
        {
            if (ReceivedUser == null) return;
            FirstName = ReceivedUser.FirstName;
            LastName = ReceivedUser.LastName;
            Email = ReceivedUser.UserEmail;
            Mobile = ReceivedUser.UMobile;
        }

        private async Task UpdateButton_Clicked()
        {
            ReceivedUser.FirstName = FirstName;
            ReceivedUser.LastName = LastName;
            ReceivedUser.UserEmail = Email;
            ReceivedUser.UMobile = Mobile;

            try
            {
                await _userRepository.UpdateAsync(ReceivedUser);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                var page = Application.Current?.Windows[0].Page;
                if (page != null)
                    await page.DisplayAlert("Update Error", ex.Message, "OK");
            }
        }
        private async Task DeleteButton_Clicked()
        {
            // 1. שאלת אבטחה לפני מחיקה



            // 2. ביצוע המחיקה מ-Firebase
            await _userRepository.DeleteAsync(ReceivedUser);

            // 3. בדיקה: מי המשתמש המחובר כרגע?
            var app = (App.Current as App);
            var loggedInUser = app.CurrentUser;

            // 4. השוואה: האם המשתמש שאני מוחק (ReceivedUser) הוא המשתמש המחובר (loggedInUser)?
            // אנו משווים לפי אימייל כי זה מזהה ייחודי
            bool isSelfDelete = loggedInUser != null && ReceivedUser.UserEmail == loggedInUser.UserEmail;

            if (isSelfDelete)
            {
                // === תרחיש א': אני מוחק את עצמי ===
                // אנחנו חייבים לזרוק את המשתמש החוצה למסך ההתחברות

                app.CurrentUser = null; // איפוס המשתמש באפליקציה

                // החלפת העמוד הראשי של האפליקציה (איפוס ניווט מלא)
                // וודא שיש לך למעלה: using AlonAppGame.Views;
                Application.Current.Windows[0].Page = new NavigationPage(ServiceHelper.GetService<SignInPage>());
            }
            else
            {
                // === תרחיש ב': אדמין מוחק משתמש אחר ===
                // אנחנו רוצים להישאר באפליקציה ולחזור לרשימה או לדף הראשי

                // אופציה 1: חזרה לדף שממנו באת (למשל רשימת המשתמשים)
                await Shell.Current.GoToAsync("..");

                // אופציה 2: אם אתה רוצה דווקא לדף הראשי (MainPage), תחליף את השורה למעלה בזו:
                // await Shell.Current.GoToAsync("///MainPage");
            }

        }
        // הוסף את זה בתוך המחלקה UserDetailsPageViewModel
        public bool IsAdmin
        {
            get
            {
                // שולפים את המשתמש שמחובר כרגע לאפליקציה
                var currentUser = (App.Current as App)?.CurrentUser;

                // מחזירים אמת רק אם יש משתמש והוא מוגדר כמנהל
                return currentUser != null && currentUser.IsAdmin;
            }
        }
    }
}
