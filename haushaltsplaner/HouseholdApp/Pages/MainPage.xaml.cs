using HouseholdApp.PageModels;
using Microsoft.Maui.Controls;

namespace HouseholdApp.Pages;

public partial class MainPage : ContentPage
{
    private readonly MainPageModel _viewModel;

    public MainPage()
    {
        InitializeComponent();
        BindingContext = _viewModel = App.Current.Handler.MauiContext.Services.GetService<MainPageModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }
}