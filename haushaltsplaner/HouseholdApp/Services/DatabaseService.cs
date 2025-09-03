using HouseholdApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System.Linq;

namespace HouseholdApp.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;
        private readonly string _dbPath;

        public DatabaseService()
        {
            _dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "household.db3");
            _database = new SQLiteAsyncConnection(_dbPath);
        }

        public async Task InitializeAsync()
        {
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<TaskItem>();

            // Prüfen, ob die Spalte IsReceived bereits existiert
            var tableInfo = await _database.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM pragma_table_info('TaskItem') WHERE name = 'IsReceived'"
            );

            if (tableInfo == 0) // Spalte existiert noch nicht
            {
                await _database.ExecuteAsync("ALTER TABLE TaskItem ADD COLUMN IsReceived INTEGER DEFAULT 0");

                // Migration: Setze IsReceived für bestehende Aufgaben
                var tasks = await _database.Table<TaskItem>().ToListAsync();
                foreach (var task in tasks)
                {
                    task.IsReceived = !string.IsNullOrEmpty(task.AssignedTo);
                    await _database.UpdateAsync(task);
                }
            }

            // Seed users if none exist
            var userCount = await _database.Table<User>().CountAsync();
            if (userCount == 0)
            {
                await _database.InsertAllAsync(new List<User>
                {
                    new User { Username = "mario", Password = "password123" },
                    new User { Username = "loic", Password = "password456" }
                });
            }
        }

        public async Task DeleteDatabaseAsync()
        {
            await _database.CloseAsync();
            if (File.Exists(_dbPath))
            {
                File.Delete(_dbPath);
            }
            _database = new SQLiteAsyncConnection(_dbPath);
            await InitializeAsync(); // Datenbank neu erstellen
        }

        public Task<List<TaskItem>> GetTasksAsync()
        {
            return _database.Table<TaskItem>().ToListAsync();
        }

        public Task<TaskItem> GetTaskByIdAsync(int id)
        {
            return _database.Table<TaskItem>().Where(t => t.Id == id).FirstOrDefaultAsync();
        }

        public Task<int> SaveTaskAsync(TaskItem task)
        {
            if (task.Id != 0)
                return _database.UpdateAsync(task);
            else
                return _database.InsertAsync(task);
        }

        public Task<List<User>> GetUsersAsync()
        {
            return _database.Table<User>().ToListAsync();
        }

        public Task<User> GetUserByUsernameAsync(string username)
        {
            return _database.Table<User>()
                           .Where(u => u.Username == username)
                           .FirstOrDefaultAsync();
        }

        public Task<int> SaveUserAsync(User user)
        {
            if (user.Id != 0)
                return _database.UpdateAsync(user);
            else
                return _database.InsertAsync(user);
        }
    }
}