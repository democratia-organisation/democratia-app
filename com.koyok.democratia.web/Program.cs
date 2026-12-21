using com.koyok.democratia.Lib;
using Microsoft.Maui.Essentials.Web;
using Microsoft.Maui.Platform.Web;
using Microsoft.Maui.Platform.Web.Hosting;

namespace com.koyok.democratia.web
{
    public class WebApp : WebMauiApplication
    {
        protected override MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiAppWeb<App>()
                .UseWebEssentials()
                .ConfigureSharedApp();
            builder.Services.AddSingleton<IRefreshTokenVault, WebRefreshTokenVault>();

            return builder.Build();
        }
    }

    public static class Program
    {
        public static Task Main() => new WebApp().RunAsync();
    }
}