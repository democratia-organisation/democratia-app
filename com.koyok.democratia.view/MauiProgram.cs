using com.koyok.democratia.Domain.Exception;
using com.koyok.democratia.Extension;
using com.koyok.democratia.Lib;
using com.koyok.democratia.UI;
using com.koyok.democratia.view.Resources.Localization;
#if WINDOWS
using com.koyok.democratia.WinUI;
#endif
#if BROWSER
using Microsoft.Maui.Essentials.Web;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.Platform.Web.Hosting;
#endif

using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;
using Syncfusion.Maui.Toolkit.Hosting;
using System.Diagnostics;
using System.Text;

namespace com.koyok.democratia
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            MauiAppBuilder builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>()
                .UseMauiCommunityToolkit(options =>
                {
                    options.SetShouldEnableSnackbarOnWindows(true);
                })
                .ConfigureSharedApp();
            return builder.Build();
        }
        public static MauiAppBuilder ConfigureSharedApp(this MauiAppBuilder builder)
        {
            builder
#if ANDROID || IOS || MACCATALYST || WINDOWS
                .ConfigureSyncfusionCore()
                .ConfigureSyncfusionToolkit()
#endif
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddSingleton<ILocalizationService, LocalizationService>();
            builder.Services.AddSingleton<IRefreshTokenVault, NativeRefreshTokenVault>();
            builder.Services.AddServices();
            builder.Services.AddRemoteRepositories();
            builder.SetUrl();

#if DEBUG
            builder.Logging.AddDebug();
            builder.Services.AddLogging(configure => configure.AddDebug());
#endif
#if ANDROID || WINDOWS
            builder.Services.AddSingleton<IDeviceInstallationService, DeviceInstallationService>();
#endif



            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
                GererErreur((e.ExceptionObject as Exception)!, "AppDomain.UnhandledException");

            TaskScheduler.UnobservedTaskException += (sender, e) =>
                GererErreur(e.Exception, "TaskScheduler.UnobservedTaskException");

            return builder;

        }
        private static void GererErreur(Exception ex, string source)
        {
            if (ex is TooManyRequestException exception)
            {
                var compteur = exception.Delay;
                Task.Run(exception.CountdownAsync);
                Task.Run(async () => await App.Current!.Windows[0].Page!.DisplayAlertAsync(AppResources.toomanyRequest, string.Format(AppResources.DetailBusy, compteur), "OK"));
                return;
            }
            var message = $"Source: {source} | Erreur: {ex.Message} | StackTrace: {ex.StackTrace ?? ""}";

            Debug.WriteLine($"[GLOBAL ERROR] {message}");
            if (ex?.StackTrace != null)
                Debug.WriteLine(ex.StackTrace);

            using FileStream file = File.Create($"{Path.Combine(FileSystem.Current.AppDataDirectory, $"error_{DateTime.Now:HH-mm-ss_dddd-dd_MM_yyyy}.log")}");
            file.Write(Encoding.UTF8.GetBytes(message));
            file.Write(Encoding.UTF8.GetBytes(Environment.NewLine));
            file.Write(Encoding.UTF8.GetBytes(ex?.StackTrace ?? string.Empty));
        }

    }
}
