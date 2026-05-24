using AlonAppGame.Models; // וודא שהמודל של המשתמש מוכר (בשביל CurrentUser)
using AlonAppGame.Views;
using AlonAppGame.Helper;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AlonAppGame.ViewModels
{
    public class AppShellViewModel
    {
        public ICommand LogoutCommand { get; }

        // --- 1. הוספנו את הפקודה החדשה ---
        public ICommand AccountCommand { get; }

        public ICommand AdminLoginCommand { get; }
        public ICommand HomeCommand { get; }
        public ICommand TripsListCommand { get; }
        public ICommand MyTripsCommand { get; }

        public bool IsAdmin { get => (App.Current as App)?.CurrentUser?.IsAdmin ?? false; }

        public AppShellViewModel()
        {
            AdminLoginCommand = new Command(OpenAdminLogin);
            LogoutCommand = new Command(async () => await Logout());
            HomeCommand = new Command(HomePage);

            AccountCommand = new Command(async () => await GoToUserDetails());
            TripsListCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(Views.TripsListPage)));
            MyTripsCommand = new Command(async () => await Shell.Current.GoToAsync("MyTripsPage"));
        }

        // --- 3. הפונקציה שמנווטת לדף העדכון הקיים ---
        private async Task GoToUserDetails()
        {
            // שליפת המשתמש המחובר
            var currentUser = (App.Current as App)?.CurrentUser;

            if (currentUser != null)
            {
                // יצירת החבילה למשלוח
                var navParam = new Dictionary<string, object>
                {
                    // חשוב מאוד: השם "UserToUpdate" חייב להיות זהה למה שמוגדר ב-UserDetailsPageViewModel
                    { "UserToUpdate", currentUser }
                };

                // ניווט לדף העדכון
                await Shell.Current.GoToAsync(nameof(UserDetailsPage), navParam);
            }
        }

        private async void OpenAdminLogin(object obj)
        {
            await Shell.Current.GoToAsync(nameof(AdminPage));
        }

        private async void HomePage(object obj)
        {
            await Shell.Current.GoToAsync($"///{nameof(MainPage)}");
        }

        private async Task Logout()
        {
            (App.Current as App)!.CurrentUser = null;

            // איפוס האפליקציה וחזרה למסך הכניסה
            Application.Current!.Windows[0].Page = new NavigationPage(ServiceHelper.GetService<SignInPage>());
        }
    }
}
