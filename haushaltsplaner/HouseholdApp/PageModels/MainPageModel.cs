using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HouseholdApp.Models;
using HouseholdApp.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace HouseholdApp.PageModels
{
    public partial class MainPageModel : ObservableObject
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

        private string _selectedMenuOption;
        public string SelectedMenuOption
        {
            get => _selectedMenuOption;
            set
            {
                if (SetProperty(ref _selectedMenuOption, value))
                {
                    FilterTasks();
                }
            }
        }

        [ObservableProperty]
        private bool _isMenuVisible;

        public MainPageModel(DatabaseService databaseService, NavigationService navigationService, AuthService authService)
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
            var userTasks = tasks.Where(t => t.AssignedTo == currentUser.Username).ToList(); // Erhaltene Aufträge
            Tasks.Clear();
            if (userTasks.Count == 0)
            {
                await Application.Current.MainPage.DisplayAlert("Info", $"Keine erhaltenen Aufgaben für {currentUser.Username} gefunden.", "OK");
            }
            foreach (var task in userTasks)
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
        private async Task ToggleTask(TaskItem task)
        {
            task.IsCompleted = !task.IsCompleted;
            await _databaseService.SaveTaskAsync(task);
            FilterTasks();
        }

        [RelayCommand]
        private async Task ViewDetails(TaskItem task)
        {
            var detailPageModel = App.Current.Handler.MauiContext.Services.GetService<TaskDetailPageModel>();
            detailPageModel.TaskId = task.Id;
            await _navigationService.NavigateToAsync("task");
        }

        [RelayCommand]
        private async Task NavigateToMainPage()
        {
            await LoadTasksAsync();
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
            await _navigationService.NavigateToAsync("AssignedTasksPage");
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