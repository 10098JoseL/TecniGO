using Microsoft.Extensions.Logging;
using TecniGo.Fronted.Features.ClientDashboard.ViewModels;
using TecniGo.Fronted.Features.ClientDashboard.Views;
using TecniGo.Fronted.Features.Welcome.ViewModels;
using TecniGo.Fronted.Features.Welcome.Views;
using TecniGo.Fronted.Services.Presentation;
using IconFont.Maui.FluentIcons;
using MPowerKit.Lottie;

namespace TecniGo.Fronted;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMPowerKitLottie()
            .UseFluentIconsFilled()
            .UseFluentIconsRegular();

        // Dependency Injection
        builder.Services.AddTransient<AppShell>();
        builder.Services.AddTransient<WelcomePage>();
        builder.Services.AddTransient<WelcomeViewModel>();
        builder.Services.AddTransient<ProfileSelectionPage>();
        builder.Services.AddTransient<ProfileSelectionViewModel>();
        builder.Services.AddTransient<ClientDashboardPage>();
        builder.Services.AddTransient<ClientDashboardViewModel>();

        builder.Services.AddSingleton<
            IUserDialogService,
            MauiUserDialogService>();

        // Fonts
        builder.ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
