namespace AlonAppGame.Helper
{
    // נותן גישה לכל שירות/דף שרשום ב-DI container (MauiProgram).
    // משמש במקומות שבהם אי אפשר להזריק דרך constructor (למשל ניווט ידני).
    public static class ServiceHelper
    {
        public static T GetService<T>() where T : notnull
            => IPlatformApplication.Current!.Services.GetRequiredService<T>();
    }
}
