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
            builder.ViewModels();
            builder.Views();
#endif
            return builder.Build();
        }

        // רישום תקיית וויוז וכל מה שבפנים ליצירה מחודשת בכל פתיחה
        public static MauiAppBuilder Views(this MauiAppBuilder builder)
        {
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<DishesViewModels>();
            builder.Services.AddTransient<ProfileViewModels>();
            builder.Services.AddTransient<EditProfileViewModels>();

            return builder;
        }
        // רישום תקיית וויו מודלס וכל מה שבפנים ליצירה מחודשת בכל פתיחה
        public static MauiAppBuilder ViewModels(this MauiAppBuilder builder)
        {
            builder.Services.AddTransient<LoginViewModels>();
            builder.Services.AddTransient<RegisterViewModels>();
            builder.Services.AddTransient<MainViewModels>();
            builder.Services.AddTransient<DishesPage>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<EditProfilePage>();

            return builder;
        }
    }
}
