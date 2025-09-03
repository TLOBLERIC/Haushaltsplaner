using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HouseholdApp.Models;
using HouseholdApp.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace HouseholdApp.PageModels
{
    public partial class AssignedTasksPageModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private readonly NavigationService _navigationService;
        private readonly AuthService _authService;

        [ObservableProperty]
        private ObservableCollection<TaskItem> _tasks;

        [ObservableProperty]
        private ObservableCollection<TaskItem> _filteredTasks;

        [ObservableProperty]
        private ObservableCollection<string> _menuOptions;

        [ObservableProperty]
        private string _selectedMenuOption;

        [ObservableProperty]
        private bool _isMenuVisible;

        public AssignedTasksPageModel(DatabaseService databaseService, NavigationService navigationService, AuthService authService)
        {
            _databaseService = databaseService;
            _navigationService = navigationService;
            _authService = authService;
            Tasks = new ObservableCollection<TaskItem>();
            FilteredTasks = new ObservableCollection<TaskItem>();
            MenuOptions = new ObservableCollection<string> { "Alle", "Zu erledigen", "Erledigt" };
            SelectedMenuOption = MenuOptions.First();
            IsMenuVisible = false;
        }

        public async Task InitializeAsync()
        {
            await _databaseService.InitializeAsync();
            await LoadTasksAsync();
        }

        public async Task LoadTasksAsync()
        {
            var currentUser = _authService.GetCurrentUser();
            if (currentUser == null)
            {
                await Application.Current.MainPage.DisplayAlert("Fehler", "Kein Benutzer eingeloggt.", "OK");
                await _navigationService.NavigateToAsync("LoginPage");
                return;
            }

            var tasks = await _databaseService.GetTasksAsync();
            var assignedTasks = tasks.Where(t => t.CreatedBy == currentUser.Username).ToList(); // Erteilte Aufträge
            Tasks.Clear();
            if (assignedTasks.Count == 0)
            {
                await Application.Current.MainPage.DisplayAlert("Info", $"Keine erteilten Aufgaben von {currentUser.Username} gefunden.", "OK");
            }
            foreach (var task in assignedTasks)
            {
                Tasks.Add(task);
            }
            FilterTasks();
        }

        private void FilterTasks()
        {
            FilteredTasks.Clear();
            if (SelectedMenuOption == "Alle")
            {
                foreach (var task in Tasks)
                {
                    FilteredTasks.Add(task);
                }
            }
            else if (SelectedMenuOption == "Zu erledigen")
            {
                foreach (var task in Tasks.Where(t => !t.IsCompleted))
                {
                    FilteredTasks.Add(task);
                }
            }
            else if (SelectedMenuOption == "Erledigt")
            {
                foreach (var task in Tasks.Where(t => t.IsCompleted))
                {
                    FilteredTasks.Add(task);
                }
            }
        }

        [RelayCommand]
        private async Task CreateTask()
        {
            await _navigationService.NavigateToAsync("createTask");
        }

        [RelayCommand]
        private async Task EditTask(TaskItem task)
        {
            var editPageModel = App.Current.Handler.MauiContext.Services.GetService<TaskEditPageModel>();
            editPageModel.TaskId = task.Id;
            await _navigationService.NavigateToAsync("editTask");
        }

        [RelayCommand]
        private async Task NavigateToMainPage()
        {
            await _navigationService.NavigateToAsync("MainPage");
            IsMenuVisible = false;
        }

        [RelayCommand]
        private async Task NavigateToCreateTask()
        {
            await _navigationService.NavigateToAsync("createTask");
            IsMenuVisible = false;
        }

        [RelayCommand]
        private async Task NavigateToAssignedTasks()
        {
            await LoadTasksAsync();
            IsMenuVisible = false;
        }

        [RelayCommand]
        private void ToggleMenu()
        {
            IsMenuVisible = !IsMenuVisible;
        }

        [RelayCommand]
        private async Task Logout()
        {
            _authService.Logout();
            await _navigationService.NavigateToAsync("LoginPage");
            IsMenuVisible = false;
        }
    }
}