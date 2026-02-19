using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using AlonAppGame.Views; 
using AlonAppGame.ViewModels; 

namespace AlonAppGame
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("MaterialSymbolsOutlined.ttf", "MyMaterialSymbols");
                });

            // >>> כאן אנחנו רושמים את העמודים וה-ViewModels למערכת <<<
            builder.Services.AddTransient<SignInPage>();
            builder.Services.AddTransient<SignInPageViewModel>();
            builder.Services.AddTransient<UsersListPage>();
            builder.Services.AddTransient<UsersListPageViewModel>();
            // הערה: כדאי מאוד להוסיף כאן גם את עמוד ההרשמה שראיתי שיש לך
            builder.Services.AddTransient<SignUpPage>();
            builder.Services.AddTransient<SignUpPageViewModel>();

            // וגם את עמוד הבית
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddTransient<AdminPage>();
            builder.Services.AddTransient<AdminPageViewModel>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}