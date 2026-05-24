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
            Routing.RegisterRoute(nameof(AddTripPage), typeof(AddTripPage));
            Routing.RegisterRoute("QuestionnairePage", typeof(QuestionnairePage));
            Routing.RegisterRoute("ResultsPage", typeof(ResultsPage));
            Routing.RegisterRoute("TripViewPage", typeof(TripViewPage));
            Routing.RegisterRoute("MyTripsPage", typeof(MyTripsPage));
            Routing.RegisterRoute(nameof(TripsListPage), typeof(TripsListPage));
            Routing.RegisterRoute("TripDetailsPage", typeof(TripDetailsPage));
        }

    }
    
}
