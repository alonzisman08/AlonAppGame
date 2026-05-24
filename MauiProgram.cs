using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using AlonAppGame.Views;
using AlonAppGame.ViewModels;
using AlonAppGame.Service;
using AlonAppGame.Service.AI;
using AlonAppGame.Service.DBService;
using AlonAppGame.Service.DBService.Firebase;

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

            // ===== Firebase service layer (interfaces + repositories) =====
            builder.Services.AddSingleton<IAppLogger, LogService>();
            builder.Services.AddSingleton<IAuthService, FirebaseAuthService>();
            builder.Services.AddSingleton<IAppUserRepository, FirebaseUsersRepository>();
            builder.Services.AddSingleton<ITripRepository, FirebaseTripsRepository>();
            builder.Services.AddSingleton<IAITripService, GroqTripService>();

            // >>> כאן אנחנו רושמים את העמודים וה-ViewModels למערכת <<<
            builder.Services.AddTransient<SignInPage>();
            builder.Services.AddTransient<SignInPageViewModel>();
            builder.Services.AddTransient<UsersListPage>();
            builder.Services.AddTransient<UsersListPageViewModel>();
            builder.Services.AddTransient<UserDetailsPage>();
            builder.Services.AddTransient<UserDetailsPageViewModel>();
            // הערה: כדאי מאוד להוסיף כאן גם את עמוד ההרשמה שראיתי שיש לך
            builder.Services.AddTransient<SignUpPage>();
            builder.Services.AddTransient<SignUpPageViewModel>();

            // וגם את עמוד הבית
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddTransient<AdminPage>();
            builder.Services.AddTransient<AdminPageViewModel>();
            builder.Services.AddTransient<AddTripPage>();
            builder.Services.AddTransient<AddTripPageViewModel>();
            builder.Services.AddTransient<TripsListPage>();
            builder.Services.AddTransient<TripsListPageViewModel>();
            builder.Services.AddTransient<TripDetailsPage>();
            builder.Services.AddTransient<TripDetailsPageViewModel>();
            builder.Services.AddTransient<QuestionnairePage>();
            builder.Services.AddTransient<QuestionnairePageViewModel>();
            builder.Services.AddTransient<ResultsPage>();
            builder.Services.AddTransient<ResultsPageViewModel>();
            builder.Services.AddTransient<TripViewPage>();
            builder.Services.AddTransient<TripViewPageViewModel>();
            builder.Services.AddTransient<MyTripsPage>();
            builder.Services.AddTransient<MyTripsPageViewModel>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}