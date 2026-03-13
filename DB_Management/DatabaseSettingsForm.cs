using DB_Management.Models;
using DB_Management.Services;

namespace DB_Management
{
    public sealed class DatabaseSettingsForm : Form
    {
        private readonly bool _allowCancel;
        private readonly TextBox _txtHost;
        private readonly NumericUpDown _nudPort;
        private readonly TextBox _txtDatabase;
        private readonly TextBox _txtUser;
        private readonly TextBox _txtPassword;
        private readonly Label _lblStatus;

        public DatabaseSettings Settings { get; private set; }

        public DatabaseSettingsForm(DatabaseSettings settings, bool allowCancel)
        {
            _allowCancel = allowCancel;
            Settings = NormalizeDefaults(settings);

            Text = "Database Settings";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(470, 360);

            Label lblTitle = new()
            {
                Text = "Configure your database connection",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 20)
            };

            Label lblHint = new()
            {
                Text = "Enter the MySQL server details used by this app.",
                AutoSize = true,
                Location = new Point(24, 54)
            };

            _txtHost = CreateTextBox(170, 94, Settings.Server);
            _nudPort = new NumericUpDown
            {
                Location = new Point(170, 134),
                Size = new Size(120, 27),
                Minimum = 1,
                Maximum = 65535,
                Value = Math.Max(1, Settings.Port)
            };
            _txtDatabase = CreateTextBox(170, 174, Settings.Database);
            _txtUser = CreateTextBox(170, 214, Settings.User);
            _txtPassword = CreateTextBox(170, 254, Settings.Password);
            _txtPassword.UseSystemPasswordChar = true;

            Button btnTest = new()
            {
                Text = "Test Connection",
                Location = new Point(24, 300),
                Size = new Size(126, 30)
            };
            btnTest.Click += btnTest_Click;

            Button btnSave = new()
            {
                Text = "Save",
                Location = new Point(280, 300),
                Size = new Size(75, 30)
            };
            btnSave.Click += btnSave_Click;

            Button btnCancel = new()
            {
                Text = "Cancel",
                Location = new Point(365, 300),
                Size = new Size(75, 30),
                Enabled = allowCancel
            };
            btnCancel.Click += (_, _) =>
            {
                if (_allowCancel)
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            };

            _lblStatus = new Label
            {
                AutoSize = false,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(24, 336),
                Size = new Size(416, 24),
                Text = allowCancel
                    ? "Update settings and save when ready."
                    : "Database setup is required before continuing."
            };

            Controls.Add(lblTitle);
            Controls.Add(lblHint);
            Controls.Add(CreateLabel("Host", 24, 97));
            Controls.Add(_txtHost);
            Controls.Add(CreateLabel("Port", 24, 137));
            Controls.Add(_nudPort);
            Controls.Add(CreateLabel("Database", 24, 177));
            Controls.Add(_txtDatabase);
            Controls.Add(CreateLabel("Username", 24, 217));
            Controls.Add(_txtUser);
            Controls.Add(CreateLabel("Password", 24, 257));
            Controls.Add(_txtPassword);
            Controls.Add(btnTest);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(_lblStatus);

            AcceptButton = btnSave;
            CancelButton = allowCancel ? btnCancel : null;
        }

        private async void btnTest_Click(object? sender, EventArgs e)
        {
            if (!TryBuildSettings(out DatabaseSettings? databaseSettings))
            {
                return;
            }

            await TryTestConnectionAsync(databaseSettings!, showSuccessMessage: true);
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            if (!TryBuildSettings(out DatabaseSettings? databaseSettings))
            {
                return;
            }

            bool ok = await TryTestConnectionAsync(databaseSettings!, showSuccessMessage: false);
            if (!ok)
            {
                return;
            }

            Settings = databaseSettings!;
            DialogResult = DialogResult.OK;
            Close();
        }

        private bool TryBuildSettings(out DatabaseSettings? databaseSettings)
        {
            databaseSettings = null;

            if (string.IsNullOrWhiteSpace(_txtHost.Text) ||
                string.IsNullOrWhiteSpace(_txtDatabase.Text) ||
                string.IsNullOrWhiteSpace(_txtUser.Text))
            {
                _lblStatus.Text = "Host, database, and username are required.";
                return false;
            }

            databaseSettings = new DatabaseSettings
            {
                Server = _txtHost.Text.Trim(),
                Port = Convert.ToUInt32(_nudPort.Value),
                Database = _txtDatabase.Text.Trim(),
                User = _txtUser.Text.Trim(),
                Password = _txtPassword.Text
            };

            return true;
        }

        private async Task<bool> TryTestConnectionAsync(DatabaseSettings databaseSettings, bool showSuccessMessage)
        {
            ToggleBusyState(true);

            try
            {
                StudentRepository repository = new(databaseSettings);
                await repository.TestConnectionAsync();

                _lblStatus.Text = "Connection succeeded.";
                if (showSuccessMessage)
                {
                    MessageBox.Show(
                        "The database connection worked.",
                        "Connection Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                return true;
            }
            catch (Exception ex)
            {
                _lblStatus.Text = "Connection failed.";
                MessageBox.Show(
                    $"Unable to connect with these database settings.\n\n{ex.Message}",
                    "Connection Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                ToggleBusyState(false);
            }
        }

        private void ToggleBusyState(bool isBusy)
        {
            UseWaitCursor = isBusy;
            foreach (Control control in Controls)
            {
                control.Enabled = !isBusy || control == _lblStatus;
            }

            _lblStatus.Enabled = true;
        }

        private static Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        private static TextBox CreateTextBox(int x, int y, string value)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(270, 27),
                Text = value
            };
        }

        private static DatabaseSettings NormalizeDefaults(DatabaseSettings settings)
        {
            DatabaseSettings normalized = settings.Clone();

            if (string.IsNullOrWhiteSpace(normalized.Server))
            {
                normalized.Server = "localhost";
            }

            if (normalized.Port == 0)
            {
                normalized.Port = 3306;
            }

            if (string.IsNullOrWhiteSpace(normalized.Database) ||
                string.Equals(normalized.Database, "your_database_name", StringComparison.OrdinalIgnoreCase))
            {
                normalized.Database = "demo_students_database";
            }

            if (string.IsNullOrWhiteSpace(normalized.User) ||
                string.Equals(normalized.User, "your_mysql_user", StringComparison.OrdinalIgnoreCase))
            {
                normalized.User = "root";
            }

            if (string.Equals(normalized.Password, "your_mysql_password", StringComparison.OrdinalIgnoreCase))
            {
                normalized.Password = string.Empty;
            }

            return normalized;
        }
    }
}
