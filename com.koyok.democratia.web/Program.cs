using Microsoft.Maui.Essentials.Web;
using Microsoft.Maui.Hosting;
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

            return builder.Build();
        }
    }

    public static class Program
    {
        public static Task Main() => new WebApp().RunAsync();
    }
}