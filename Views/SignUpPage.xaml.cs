using AlonAppGame.ViewModels;
using AlonAppGame.Helper;

namespace AlonAppGame.Views;

public partial class SignUpPage : ContentPage
{
	// constructor ריק נדרש כי הדף מוגדר כ-{DataTemplate} ב-AppShell.xaml.
	// את ה-ViewModel מושכים מה-DI container.
	public SignUpPage()
	{
		InitializeComponent();
        BindingContext = ServiceHelper.GetService<SignUpPageViewModel>();
    }
}