using AlonAppGame.Models;
using AlonAppGame.Service.DBService;
using AlonAppGame.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace AlonAppGame.ViewModels
{
    public class UsersListPageViewModel : ViewModelBase
    {
        #region Fields
        private string? _searchText; //Text entered in the search bar3
        private ObservableCollection<AppUser> _allUsers;
        private AppUser? _selectedUser;
        #endregion

        #region Properties
        public AppUser? SelectedUser
        {
            get => _selectedUser;
            set
            {
                if (_selectedUser != value)
                {
                    _selectedUser = value;
                    OnPropertyChanged();

                    // ברגע שהמשתנה הזה מתעדכן (כלומר, מישהו לחץ על הרשימה)
                    // אנחנו קוראים לפונקציה שעוברת דף
                    if (_selectedUser != null)
                    {
                        GoToUserDetails(_selectedUser);
                    }
                }
            }
        }
        public string? SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                    //Update the command state when SearchText change
                    ClearFilterCommand?.ChangeCanExecute();
                }
            }
        }
        public ObservableCollection<AppUser> AllUsers 
        {
            get => _allUsers;
            set
            {
                if (_allUsers != value)
                {
                    _allUsers = value;
                    OnPropertyChanged();
                }
            }
        }
        #endregion
        #region Commands
        public Command? SearchCommand { get; }
        public Command? ClearFilterCommand { get; }
        public Command? DeleteUserCommand { get; }
        public Command? GetAllUsersCommand
        {
            get
            {
                return new Command(async () =>
                {
                    IsBusy = true; // סימון שהטעינה התחילה (יסובב את גלגל הרענון)

                    // 1. משיכת הנתונים מ-Firebase למשתנה זמני
                    var usersFromDb = await _userRepository.GetAllUserAsync();

                    // 2. ניקוי הרשימה שמוצגת על המסך
                    AllUsers.Clear();

                    // 3. הוספת המשתמשים לרשימה שמחוברת למסך
                    if (usersFromDb != null)
                    {
                        foreach (var user in usersFromDb)
                        {
                            AllUsers.Add(user);
                        }
                    }

                    IsBusy = false; // סיום טעינה
                });
            }
        }
        #endregion
        private void DeleteUser(AppUser user)
        {
            if (user != null)
            {
                // Remove the user from the ObservableCollection
                AllUsers.Remove(user);
             }
        }
        private readonly IAppUserRepository _userRepository;

        public UsersListPageViewModel(IAppUserRepository userRepository)
        {
            _userRepository = userRepository;
            //Initialize properties and commands here
            SearchCommand = new Command(async () => await OnSearch());
            ClearFilterCommand = new Command(ClearFilter, () => string.IsNullOrEmpty(SearchText));
            // Load all users from the database mockup
            //If this operation will be async, it could not be called in the constructor
            //_allUsers = new DBMokup().GetUsers();
            AllUsers = new(); // Initialize the ObservableCollection
            DeleteUserCommand = new Command<AppUser>(DeleteUser);

        }

        private void ClearFilter()
        {

            throw new NotImplementedException();

        }
        private async Task OnSearch()
        {
            // 1. שליפת כל המשתמשים מ-Firebase (כדי שיהיה לנו ממה לסנן)
            var allUsers = await _userRepository.GetAllUserAsync();

            // 3. ניקוי הרשימה שמוצגת כרגע על המסך
            AllUsers.Clear();

            // 4. בדיקה: אם תיבת החיפוש ריקה - נציג את כולם
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                foreach (var user in allUsers)
                {
                    AllUsers.Add(user);
                }
            }
            else
            {
                // 5. סינון: נחפש אם השם הפרטי או המשפחה מכילים את הטקסט (בלי רגישות לאותיות גדולות/קטנות)
                var filteredList = allUsers.Where(u =>
                    (u.FirstName != null && u.FirstName.ToLower().Contains(SearchText.ToLower())) ||
                    (u.LastName != null && u.LastName.ToLower().Contains(SearchText.ToLower())) ||
                    (u.UserEmail != null && u.UserEmail.ToLower().Contains(SearchText.ToLower()))
                );

                // הוספת התוצאות לרשימה המוצגת
                foreach (var user in filteredList)
                {
                    AllUsers.Add(user);
                }
            }
        }
        private async void GoToUserDetails(AppUser user)
        {
            var navigationParameter = new Dictionary<string, object>
    {
        { "UserToUpdate", user }
    };

            await Shell.Current.GoToAsync(nameof(UserDetailsPage), navigationParameter);
            SelectedUser = null;
        }
    }
}
