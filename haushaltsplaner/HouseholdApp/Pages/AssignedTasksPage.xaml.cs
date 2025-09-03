using HouseholdApp.PageModels;
using Microsoft.Maui.Controls;

namespace HouseholdApp.Pages;

public partial class AssignedTasksPage : ContentPage
{
    private readonly AssignedTasksPageModel _viewModel;

    public AssignedTasksPage()
    {
        InitializeComponent();
        BindingContext = _viewModel = App.Current.Handler.MauiContext.Services.GetService<AssignedTasksPageModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }
}