using HouseholdApp.Models;
using System.Threading.Tasks;

namespace HouseholdApp.Services
{
    public class AuthService
    {
        private readonly DatabaseService _databaseService;
        private User _currentUser;

        public AuthService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            var user = await _databaseService.GetUserByUsernameAsync(username);
            if (user != null && user.Password == password)
            {
                _currentUser = user;
                return true;
            }
            return false;
        }

        public void Logout()
        {
            _currentUser = null;
        }

        public User GetCurrentUser()
        {
            return _currentUser;
        }

        public async Task<bool> RegisterAsync(string username, string password)
        {
            var existingUser = await _databaseService.GetUserByUsernameAsync(username);
            if (existingUser != null)
            {
                return false; // Benutzer existiert bereits
            }

            var newUser = new User
            {
                Username = username,
                Password = password
            };

            await _databaseService.SaveUserAsync(newUser);
            return true;
        }
    }
}