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
                StudentRepository repository = new(settings.Database);

                using LoginForm loginForm = new(settings.Users);
                if (loginForm.ShowDialog() != DialogResult.OK || loginForm.LoggedInUser is null)
                {
                    return;
                }

                Application.Run(new Form1(repository, loginForm.LoggedInUser));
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
    }
}
