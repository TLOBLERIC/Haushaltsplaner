using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HouseholdApp.Models;
using HouseholdApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace HouseholdApp.PageModels
{
    public partial class TaskCreatePageModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private readonly NavigationService _navigationService;
        private readonly AuthService _authService;

        [ObservableProperty]
        private string _taskName;

        [ObservableProperty]
        private string _description;

        [ObservableProperty]
        private DateTime _dueDate;

        [ObservableProperty]
        private ObservableCollection<User> _users;

        [ObservableProperty]
        private User _selectedUser;

        [ObservableProperty]
        private ObservableCollection<int> _durations;

        [ObservableProperty]
        private int _estimatedDuration;

        [ObservableProperty]
        private bool _isMenuVisible;

        [ObservableProperty]
        private ObservableCollection<string> _priorities;

        [ObservableProperty]
        private string _selectedPriority;

        public TaskCreatePageModel(DatabaseService databaseService, NavigationService navigationService, AuthService authService)
        {
            _databaseService = databaseService;
            _navigationService = navigationService;
            _authService = authService;
            Users = new ObservableCollection<User>();
            Durations = new ObservableCollection<int>(Enumerable.Range(5, 115).Where(i => i % 5 == 0));
            Priorities = new ObservableCollection<string> { "Niedrig", "Mittel", "Hoch" };
            DueDate = DateTime.Today;
            EstimatedDuration = 30;
            SelectedPriority = "Mittel";
            IsMenuVisible = false;
        }

        public async Task InitializeAsync()
        {
            await _databaseService.InitializeAsync();

            var users = await _databaseService.GetUsersAsync();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }

        [RelayCommand]
        private async Task CreateTask()
        {
            if (string.IsNullOrWhiteSpace(TaskName))
            {
                await Application.Current.MainPage.DisplayAlert("Fehler", "Bitte geben Sie einen Namen für die Aufgabe ein.", "OK");
                return;
            }

            if (SelectedUser == null)
            {
                await Application.Current.MainPage.DisplayAlert("Fehler", "Bitte wählen Sie einen Benutzer aus.", "OK");
                return;
            }

            var currentUser = _authService.GetCurrentUser();
            if (currentUser == null)
            {
                await Application.Current.MainPage.DisplayAlert("Fehler", "Kein Benutzer eingeloggt.", "OK");
                await _navigationService.NavigateToAsync("LoginPage");
                return;
            }

            var task = new TaskItem
            {
                Name = TaskName,
                Description = Description,
                DueDate = DueDate,
                IsCompleted = false,
                AssignedTo = SelectedUser.Username,
                CreatedBy = currentUser.Username,
                EstimatedDuration = EstimatedDuration,
                Priority = SelectedPriority,
                IsReceived = true // Setze IsReceived auf true
            };

            await _databaseService.SaveTaskAsync(task);
            await _navigationService.GoBackAsync();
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