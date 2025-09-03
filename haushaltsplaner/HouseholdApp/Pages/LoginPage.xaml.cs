using HouseholdApp.PageModels;
using Microsoft.Maui.Controls;

namespace HouseholdApp.Pages;

public partial class LoginPage : ContentPage
{
    private LoginPageModel _viewModel;

    public LoginPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (App.Current?.Handler?.MauiContext?.Services != null)
        {
            _viewModel = App.Current.Handler.MauiContext.Services.GetService<LoginPageModel>();
            BindingContext = _viewModel;
            await _viewModel.InitializeAsync();
        }
        else
        {
            await DisplayAlert("Fehler", "Dienstinitialisierung fehlgeschlagen. Bitte App neu starten.", "OK");
        }
    }
}