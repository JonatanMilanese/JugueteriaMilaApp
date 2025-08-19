using Microsoft.Extensions.Logging;
using JugueteriaMilaApp.Services;

namespace JugueteriaMilaApp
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
                    // fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold"); // opcional
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            // Nuestros servicios (listas en memoria + estado de login)
            builder.Services.AddSingleton<UsuarioService>();
            builder.Services.AddSingleton<LoginState>();
            builder.Services.AddSingleton<JugueteService>();


            return builder.Build();
        }
    }
}
