using CommunityToolkit.Maui;
using Plugin.LocalNotification;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Venther.App.Helpers;
using Venther.App.Services.Api;
using Venther.App.Services.Interfaces;
using Venther.App.Services;
using Venther.App.Services.Mocks;
using Venther.App.ViewModels;
using Venther.App.Views.Alerts;
using Venther.App.Views.Auth;
using Venther.App.Views.Devices;
using Venther.App.Views.Home;
using Venther.App.Views.WorkOrders;

namespace Venther.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            Console.WriteLine($"[FATAL_UNHANDLED] {e.ExceptionObject}");

        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Console.WriteLine($"[FATAL_TASK] {e.Exception}");
            e.SetObserved();
        };

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .UseLocalNotification()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("Inter_24pt-Regular.ttf", "InterRegular");
                fonts.AddFont("Inter_24pt-Medium.ttf", "InterMedium");
                fonts.AddFont("Inter_24pt-SemiBold.ttf", "InterSemiBold");
                fonts.AddFont("Inter_24pt-Bold.ttf", "InterBold");
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if ANDROID
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
        {
            handler.PlatformView.Background = null;
            handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
        });
#endif

        // API & Session Infrastructure
        builder.Services.AddSingleton<ISessionService, SessionService>();
        builder.Services.AddSingleton<ICacheService, CacheService>();
        builder.Services.AddSingleton<ISyncService, SyncService>();
        builder.Services.AddTransient<AuthHeaderHandler>();

        builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
        {
            var baseUri = $"{ApiConfig.BaseUrl.TrimEnd('/')}/{ApiConfig.ApiPath.Trim('/')}/";
            client.BaseAddress = new Uri(baseUri);
        })
        .AddHttpMessageHandler<AuthHeaderHandler>();

        builder.Services.AddHttpClient("SimulatorWarmup", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(45);
        });

        // Services (Singleton)
        builder.Services.AddSingleton<IDialogService, DialogService>();
        builder.Services.AddSingleton<IAppNotificationService, AppNotificationService>();
        builder.Services.AddSingleton<ITelemetryHubService, TelemetryHubService>();
        builder.Services.AddSingleton<IAuthService, AuthService>();
        builder.Services.AddSingleton<IDeviceService, DeviceService>();
        builder.Services.AddSingleton<IClientService, ClientService>();
        builder.Services.AddSingleton<IWorkOrderService, WorkOrderService>();
        builder.Services.AddSingleton<IAlertService, AlertService>();

        // Mock Services (Singleton)
        builder.Services.AddSingleton<IDeviceProvisioningService, MockDeviceProvisioningService>();

        // ViewModels & Pages (Transient)
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<LoginViewModel>();

        builder.Services.AddTransient<ForgotPasswordPage>();
        builder.Services.AddTransient<ForgotPasswordViewModel>();

        builder.Services.AddTransient<CheckEmailPage>();
        builder.Services.AddTransient<CheckEmailViewModel>();

        builder.Services.AddTransient<ResetPasswordPage>();
        builder.Services.AddTransient<ResetPasswordViewModel>();

        builder.Services.AddTransient<PasswordResetSuccessPage>();
        builder.Services.AddTransient<PasswordResetSuccessViewModel>();

        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<HomeViewModel>();

        builder.Services.AddTransient<CompanyDevicesPage>();
        builder.Services.AddTransient<CompanyDevicesViewModel>();

        builder.Services.AddTransient<AlertsPage>();
        builder.Services.AddTransient<AlertsViewModel>();

        builder.Services.AddTransient<AlertDetailPage>();
        builder.Services.AddTransient<AlertDetailViewModel>();

        builder.Services.AddTransient<WorkOrdersPage>();
        builder.Services.AddTransient<WorkOrdersViewModel>();

        builder.Services.AddTransient<WorkOrderDetailPage>();
        builder.Services.AddTransient<WorkOrderDetailViewModel>();

        builder.Services.AddTransient<DeviceDetailPage>();
        builder.Services.AddTransient<DeviceDetailViewModel>();

        builder.Services.AddTransient<RegisterDevicePage>();
        builder.Services.AddTransient<RegisterDeviceViewModel>();

        builder.Services.AddTransient<DeviceConnectionPage>();
        builder.Services.AddTransient<DeviceConnectionViewModel>();

        builder.Services.AddTransient<DeviceActivatedPage>();
        builder.Services.AddTransient<DeviceActivatedViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
