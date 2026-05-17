using AlonAppGame.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
//using static Android.Media.MediaDrm;

namespace AlonAppGame.ViewModels
{
    public class AdminPageViewModel  : ViewModelBase
    {
        public Command GoToUsersListCommand { get; }
        public Command GoToAddTripCommand { get; }
        public Command GoToTripsListCommand { get; }

        public AdminPageViewModel()
        {
            GoToUsersListCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("UsersListPage");
            });

            GoToAddTripCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("AddTripPage");
            });

            GoToTripsListCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("TripsListPage");
            });
        }

    } 
}
