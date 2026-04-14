using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;

namespace VehiculosMAUI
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

            // Agregar HttpClient
            builder.Services.AddSingleton<HttpClient>(sp =>
            {
                var client = new HttpClient();
                // Para emulador Android, usar 10.0.2.2 en lugar de localhost
                client.BaseAddress = new Uri("http://10.0.2.2:5032/api/");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                return client;
            });

            // Registrar el servicio de vehículos
            builder.Services.AddSingleton<IVehiculoService, VehiculoService>();

            return builder.Build();
        }
    }
}
