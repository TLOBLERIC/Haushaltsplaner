using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HouseholdApp.Models;
using HouseholdApp.Services;
using System.Threading.Tasks;

namespace HouseholdApp.PageModels
{
    public partial class TaskDetailPageModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private readonly NavigationService _navigationService;
        private readonly AuthService _authService;

        [ObservableProperty]
        private TaskItem _task;

        [ObservableProperty]
        private bool _canEdit;

        [ObservableProperty]
        private int _taskId;

        [ObservableProperty]
        private bool _isMenuVisible;

        public TaskDetailPageModel(DatabaseService databaseService, NavigationService navigationService, AuthService authService)
        {
            _databaseService = databaseService;
            _navigationService = navigationService;
            _authService = authService;
            IsMenuVisible = false;
        }

        public async Task LoadTaskAsync(int taskId)
        {
            await _databaseService.InitializeAsync();
            TaskId = taskId;
            Task = await _databaseService.GetTaskByIdAsync(taskId);
            var currentUser = _authService.GetCurrentUser();
            CanEdit = currentUser != null && Task != null && Task.CreatedBy == currentUser.Username;
        }

        [RelayCommand]
        private async Task EditTask()
        {
            var editPageModel = App.Current.Handler.MauiContext.Services.GetService<TaskEditPageModel>();
            editPageModel.TaskId = TaskId;
            await _navigationService.NavigateToAsync("editTask");
        }

        [RelayCommand]
        private async Task GoBack()
        {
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