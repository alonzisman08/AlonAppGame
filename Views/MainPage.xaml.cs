using AlonAppGame.ViewModels;
using AlonAppGame.Helper;

namespace AlonAppGame.Views;

public partial class MainPage : ContentPage
{
	// constructor ריק נדרש כי הדף מוגדר כ-{DataTemplate} ב-AppShell.xaml.
	// את ה-ViewModel מושכים מה-DI container.
	public MainPage()
	{
		InitializeComponent();
		BindingContext = ServiceHelper.GetService<MainPageViewModel>();
	}
}