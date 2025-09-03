using HouseholdApp.PageModels;
using Microsoft.Maui.Controls;

namespace HouseholdApp.Pages;

public partial class TaskDetailPage : ContentPage
{
    private readonly TaskDetailPageModel _viewModel;

    public TaskDetailPage()
    {
        InitializeComponent();
        BindingContext = _viewModel = App.Current.Handler.MauiContext.Services.GetService<TaskDetailPageModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var navigationParams = Shell.Current.Navigation.NavigationStack.Last()?.BindingContext as TaskDetailPageModel;
        if (navigationParams != null)
        {
            var taskId = navigationParams.TaskId;
            await _viewModel.LoadTaskAsync(taskId);
        }
    }
}