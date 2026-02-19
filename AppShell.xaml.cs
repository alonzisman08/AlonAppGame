using AlonAppGame.ViewModels;
using AlonAppGame.Views;

namespace AlonAppGame
{
    public partial class AppShell : Shell
    {


        public AppShell()
        {
            InitializeComponent();
            this.BindingContext = new AppShellViewModel();

            // מחקנו מכאן את SignUp, SignIn ו-MainPage כי המערכת כבר מכירה אותם מה-XAML!

            // כאן נשארים *רק* הדפים שלא מופיעים ב-XAML (דפים שמנווטים אליהם באופן זמני)
            Routing.RegisterRoute(nameof(UsersListPage), typeof(UsersListPage));
            Routing.RegisterRoute(nameof(UserDetailsPage), typeof(UserDetailsPage));
            Routing.RegisterRoute(nameof(AdminPage), typeof(AdminPage));
            Routing.RegisterRoute(nameof(Views.UserDetailsPage), typeof(Views.UserDetailsPage));
        }

    }
    
}
