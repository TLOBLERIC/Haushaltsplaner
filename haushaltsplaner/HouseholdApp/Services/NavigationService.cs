using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace HouseholdApp.Services
{
    public class NavigationService
    {
        private INavigation Navigation => Application.Current.MainPage.Navigation;

        public async Task NavigateToAsync(string pageName)
        {
            Page page = pageName switch
            {
                "MainPage" => new Pages.MainPage(),
                "AssignedTasksPage" => new Pages.AssignedTasksPage(),
                "task" => new Pages.TaskDetailPage(),
                "editTask" => new Pages.TaskEditPage(),
                "createTask" => new Pages.TaskCreatePage(),
                "LoginPage" => new Pages.LoginPage(),
                _ => throw new ArgumentException($"Seite '{pageName}' ist nicht registriert.")
            };

            await Navigation.PushAsync(page);
        }

        public async Task GoBackAsync()
        {
            await Navigation.PopAsync();
        }
    }
}