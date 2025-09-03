using HouseholdApp.PageModels;
using HouseholdApp.Services;
using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;

namespace HouseholdApp;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        }).UseMauiCommunityToolkit();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        // Dependency Injection
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<NavigationService>();
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddTransient<LoginPageModel>();
        builder.Services.AddTransient<MainPageModel>();
        builder.Services.AddTransient<TaskCreatePageModel>();
        builder.Services.AddTransient<TaskDetailPageModel>();
        builder.Services.AddTransient<AssignedTasksPageModel>();
        builder.Services.AddTransient<TaskEditPageModel>();
        return builder.Build();
    }
}