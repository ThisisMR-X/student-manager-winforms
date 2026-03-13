using System.Text.Json;
using DB_Management.Models;

namespace DB_Management.Services
{
    public static class AppSettingsLoader
    {
        private const string SettingsFileName = "appsettings.json";

        public static AppSettings Load()
        {
            string path = Path.Combine(AppContext.BaseDirectory, SettingsFileName);
            if (!File.Exists(path))
            {
                throw new FileNotFoundException(
                    $"Could not find '{SettingsFileName}' in '{AppContext.BaseDirectory}'.");
            }

            string json = File.ReadAllText(path);
            AppSettings? settings = JsonSerializer.Deserialize<AppSettings>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (settings is null)
            {
                throw new InvalidOperationException("Failed to read application settings.");
            }

            if (settings.Users.Count == 0)
            {
                throw new InvalidOperationException("At least one login user must be configured.");
            }

            return settings;
        }
    }
}
