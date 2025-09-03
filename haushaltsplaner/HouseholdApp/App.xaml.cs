using Microsoft.Maui.Controls;
using System;

namespace HouseholdApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Globale Ausnahmebehandlung
        AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
        {
            var exception = args.ExceptionObject as Exception;
            Console.WriteLine($"Unhandled Exception: {exception?.Message}");
            Console.WriteLine($"Stack Trace: {exception?.StackTrace}");
        };

        TaskScheduler.UnobservedTaskException += (sender, args) =>
        {
            Console.WriteLine($"Unobserved Task Exception: {args.Exception.Message}");
            Console.WriteLine($"Stack Trace: {args.Exception.StackTrace}");
            args.SetObserved();
        };

        MainPage = new NavigationPage(new Pages.LoginPage())
        {
            BarBackgroundColor = Color.FromArgb("#4682B4"),
            BarTextColor = Colors.White
        };
    }
}