using System.IO;
using System.Text.Json;
using MeuApp.Models;

namespace MeuApp.Services
{
    public class AuthService
    {
        private readonly string _usersFilePath;

        public AuthService()
        {
            _usersFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "users.json");
        }

        public User? Login(string username, string password)
        {
            List<User> users = LoadUsers();

            return users.FirstOrDefault(user =>
                user.Username.Equals(username, StringComparison.OrdinalIgnoreCase)
                && user.Password == password
            );
        }

        private List<User> LoadUsers()
        {
            if (!File.Exists(_usersFilePath))
            {
                return new List<User>();
            }

            string json = File.ReadAllText(_usersFilePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<User>();
            }

            List<User>? users = JsonSerializer.Deserialize<List<User>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return users ?? new List<User>();
        }
    }
}