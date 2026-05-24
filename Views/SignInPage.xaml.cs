using AlonAppGame.ViewModels;
using AlonAppGame.Helper;

namespace AlonAppGame.Views;

public partial class SignInPage : ContentPage
{
    // constructor ריק נדרש כי הדף מוגדר כ-{DataTemplate} ב-AppShell.xaml.
    // את ה-ViewModel מושכים מה-DI container.
    public SignInPage()
    {
        InitializeComponent();
        this.BindingContext = ServiceHelper.GetService<SignInPageViewModel>();
    }
}

