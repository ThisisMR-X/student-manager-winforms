using System.Text.Json;
using DB_Management.Models;

namespace DB_Management.Services
{
    public static class AppSettingsLoader
    {
        private const string SettingsFileName = "appsettings.json";
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public static AppSettings Load()
        {
            string path = GetSettingsPath();
            if (!File.Exists(path))
            {
                throw new FileNotFoundException(
                    $"Could not find '{SettingsFileName}' in '{AppContext.BaseDirectory}'.");
            }

            string json = File.ReadAllText(path);
            AppSettings? settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);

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

        public static void Save(AppSettings settings)
        {
            string json = JsonSerializer.Serialize(settings, JsonOptions);
            File.WriteAllText(GetSettingsPath(), json);
        }

        public static string GetSettingsPath()
        {
            return Path.Combine(AppContext.BaseDirectory, SettingsFileName);
        }
    }
}
