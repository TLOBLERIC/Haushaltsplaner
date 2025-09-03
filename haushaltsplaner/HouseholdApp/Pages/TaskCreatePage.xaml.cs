using HouseholdApp.PageModels;
using Microsoft.Maui.Controls;

namespace HouseholdApp.Pages;

public partial class TaskCreatePage : ContentPage
{
    private readonly TaskCreatePageModel _viewModel;

    public TaskCreatePage()
    {
        InitializeComponent();
        BindingContext = _viewModel = App.Current.Handler.MauiContext.Services.GetService<TaskCreatePageModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }
}