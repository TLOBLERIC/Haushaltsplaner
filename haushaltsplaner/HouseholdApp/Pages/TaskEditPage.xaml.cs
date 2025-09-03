using HouseholdApp.PageModels;
using Microsoft.Maui.Controls;

namespace HouseholdApp.Pages;

public partial class TaskEditPage : ContentPage
{
    private readonly TaskEditPageModel _viewModel;

    public TaskEditPage()
    {
        InitializeComponent();
        BindingContext = _viewModel = App.Current.Handler.MauiContext.Services.GetService<TaskEditPageModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // TaskId wird direkt im TaskEditPageModel gesetzt, bevor die Seite navigiert wird
        if (_viewModel.TaskId != 0) // Prüfen, ob eine gültige TaskId vorhanden ist
        {
            await _viewModel.LoadTaskAsync(_viewModel.TaskId);
        }
    }
}