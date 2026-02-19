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

        public AdminPageViewModel()
        {
            // אתחול הפקודה בבנאי
            GoToUsersListCommand = new Command(async () =>
            {

                // במקום השורה הישנה עם ה-//, שים את זו:
                await Shell.Current.GoToAsync("UsersListPage");
            });
        }

    } 
}
