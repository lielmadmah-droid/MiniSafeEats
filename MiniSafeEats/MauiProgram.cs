using Microsoft.Extensions.Logging;
using MiniSafeEats.Services;
using MiniSafeEats.ViewModels;
using MiniSafeEats.Views;




namespace MiniSafeEats
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();

            builder.Services.AddSingleton<IDataBaseServices, DataBaseServices>();
            builder.LogIn();
            builder.Register();
#endif
            return builder.Build();
        }

        // רישום מסך ההתחברות ומודל התצוגה שלו ליצירה מחודשת בכל פתיחה
        public static MauiAppBuilder Register(this MauiAppBuilder builder)
        {
            builder.Services.AddTransient<RegisterViewModels>();
            builder.Services.AddTransient<RegisterPage>();
            return builder;
        }
        // רישום מסך ההרשמה ומודל התצוגה שלו ליצירה מחודשת בכל פתיחה
        public static MauiAppBuilder LogIn(this MauiAppBuilder builder)
        {
            builder.Services.AddTransient<LoginViewModels>();
            builder.Services.AddTransient<LoginPage>();
            return builder;
        }
    }
}
