using DB_Management.Models;
using DB_Management.Services;

namespace DB_Management
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                AppSettings settings = AppSettingsLoader.Load();
                StudentRepository repository = EnsureDatabaseSettings(settings);

                using LoginForm loginForm = new(settings.Users);
                if (loginForm.ShowDialog() != DialogResult.OK || loginForm.LoggedInUser is null)
                {
                    return;
                }

                Application.Run(new Form1(settings, repository, loginForm.LoggedInUser));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"The application could not start.\n\n{ex.Message}",
                    "Startup Error",
                    MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        private static StudentRepository EnsureDatabaseSettings(AppSettings settings)
        {
            while (true)
            {
                StudentRepository repository = new(settings.Database);

                try
                {
                    repository.EnsureSchemaAsync().GetAwaiter().GetResult();
                    return repository;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Please connect to a valid database to continue.\n\n{ex.Message}",
                        "Database Connection Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    using SettingsForm settingsForm = new(settings, allowCancel: false, allowUserManagement: true);
                    if (settingsForm.ShowDialog() != DialogResult.OK)
                    {
                        throw new InvalidOperationException("Database setup was cancelled.");
                    }

                    settings = settingsForm.UpdatedSettings;
                    AppSettingsLoader.Save(settings);
                }
            }
        }
    }
}
