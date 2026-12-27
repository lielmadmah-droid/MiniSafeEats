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
#endif
            builder.Services.AddSingleton<IDataBaseServices, DataBaseServices>();
            builder.Services.AddTransient<LoginViewModels>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterViewModels>();
            builder.Services.AddTransient<RegisterPage>();
            return builder.Build();
        }
    }
}
