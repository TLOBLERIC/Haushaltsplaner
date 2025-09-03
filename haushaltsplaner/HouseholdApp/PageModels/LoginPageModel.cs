using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HouseholdApp.Services;
using System.Threading.Tasks;

namespace HouseholdApp.PageModels
{
    public partial class LoginPageModel : ObservableObject
    {
        private readonly AuthService _authService;
        private readonly NavigationService _navigationService;
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private string _username;

        [ObservableProperty]
        private string _password;

        public LoginPageModel(AuthService authService, NavigationService navigationService, DatabaseService databaseService)
        {
            _authService = authService;
            _navigationService = navigationService;
            _databaseService = databaseService;
        }

        public async Task InitializeAsync()
        {
            await _databaseService.InitializeAsync();

            var currentUser = _authService.GetCurrentUser();
            if (currentUser != null)
            {
                await _navigationService.NavigateToAsync("MainPage");
            }
        }

        [RelayCommand]
        private async Task Login()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                await Application.Current.MainPage.DisplayAlert("Fehler", "Bitte Benutzername und Passwort eingeben.", "OK");
                return;
            }

            var success = await _authService.LoginAsync(Username, Password);
            if (success)
            {
                await _navigationService.NavigateToAsync("MainPage");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Fehler", "Ungültige Anmeldedaten.", "OK");
            }
        }

        [RelayCommand]
        private async Task Register()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                await Application.Current.MainPage.DisplayAlert("Fehler", "Bitte Benutzername und Passwort eingeben.", "OK");
                return;
            }

            var success = await _authService.RegisterAsync(Username, Password);
            if (success)
            {
                await Application.Current.MainPage.DisplayAlert("Erfolg", "Benutzer wurde registriert. Bitte anmelden.", "OK");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Fehler", "Benutzername existiert bereits.", "OK");
            }
        }
    }
}