using DB_Management.Models;
using DB_Management.Services;

namespace DB_Management
{
    public sealed class SettingsForm : Form
    {
        private readonly bool _allowCancel;
        private readonly bool _allowUserManagement;
        private readonly AppSettings _workingCopy;
        private readonly TextBox _txtHost;
        private readonly NumericUpDown _nudPort;
        private readonly TextBox _txtDatabase;
        private readonly TextBox _txtUser;
        private readonly TextBox _txtPassword;
        private readonly ListBox _lstUsers;
        private readonly TextBox _txtAppUsername;
        private readonly TextBox _txtAppPassword;
        private readonly ComboBox _cmbRole;
        private readonly Button _btnDeleteUser;
        private readonly Label _lblStatus;
        private int _selectedUserIndex = -1;

        public AppSettings UpdatedSettings { get; private set; }

        public SettingsForm(AppSettings settings, bool allowCancel, bool allowUserManagement)
        {
            _allowCancel = allowCancel;
            _allowUserManagement = allowUserManagement;
            _workingCopy = NormalizeDefaults(settings.Clone());
            UpdatedSettings = _workingCopy.Clone();

            Text = "Settings";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(760, 470);

            Label lblTitle = new()
            {
                Text = "Application Settings",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 18)
            };

            Label lblHint = new()
            {
                Text = "Manage database connection details and application users.",
                AutoSize = true,
                Location = new Point(24, 50)
            };

            TabControl tabs = new()
            {
                Location = new Point(24, 82),
                Size = new Size(712, 320)
            };

            TabPage dbTab = new() { Text = "Database" };
            TabPage usersTab = new() { Text = "Users" };
            tabs.TabPages.Add(dbTab);
            tabs.TabPages.Add(usersTab);

            _txtHost = CreateTextBox(160, 26, _workingCopy.Database.Server, 250);
            _nudPort = new NumericUpDown
            {
                Location = new Point(160, 66),
                Size = new Size(120, 27),
                Minimum = 1,
                Maximum = 65535,
                Value = Math.Max(1, _workingCopy.Database.Port)
            };
            _txtDatabase = CreateTextBox(160, 106, _workingCopy.Database.Database, 250);
            _txtUser = CreateTextBox(160, 146, _workingCopy.Database.User, 250);
            _txtPassword = CreateTextBox(160, 186, _workingCopy.Database.Password, 250);
            _txtPassword.UseSystemPasswordChar = true;

            Button btnTest = new()
            {
                Text = "Test Connection",
                Location = new Point(28, 230),
                Size = new Size(128, 30)
            };
            btnTest.Click += btnTest_Click;

            dbTab.Controls.Add(CreateLabel("Host", 28, 29));
            dbTab.Controls.Add(_txtHost);
            dbTab.Controls.Add(CreateLabel("Port", 28, 69));
            dbTab.Controls.Add(_nudPort);
            dbTab.Controls.Add(CreateLabel("Database", 28, 109));
            dbTab.Controls.Add(_txtDatabase);
            dbTab.Controls.Add(CreateLabel("Username", 28, 149));
            dbTab.Controls.Add(_txtUser);
            dbTab.Controls.Add(CreateLabel("Password", 28, 189));
            dbTab.Controls.Add(_txtPassword);
            dbTab.Controls.Add(btnTest);

            _lstUsers = new ListBox
            {
                Location = new Point(18, 22),
                Size = new Size(220, 220)
            };
            _lstUsers.SelectedIndexChanged += lstUsers_SelectedIndexChanged;

            _txtAppUsername = CreateTextBox(356, 36, string.Empty, 220);
            _txtAppPassword = CreateTextBox(356, 96, string.Empty, 220);
            _txtAppPassword.UseSystemPasswordChar = true;

            _cmbRole = new ComboBox
            {
                Location = new Point(356, 156),
                Size = new Size(160, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbRole.Items.AddRange(AppUser.AvailableRoles);
            _cmbRole.SelectedIndex = 2;

            Button btnNewUser = new()
            {
                Text = "New User",
                Location = new Point(18, 250),
                Size = new Size(90, 30)
            };
            btnNewUser.Click += btnNewUser_Click;

            _btnDeleteUser = new Button
            {
                Text = "Delete User",
                Location = new Point(114, 250),
                Size = new Size(100, 30)
            };
            _btnDeleteUser.Click += btnDeleteUser_Click;

            Button btnApplyUser = new()
            {
                Text = "Apply User",
                Location = new Point(356, 208),
                Size = new Size(96, 30)
            };
            btnApplyUser.Click += btnApplyUser_Click;

            Label lblUserAccess = new()
            {
                Text = _allowUserManagement
                    ? "Admins can add, edit, and remove users here."
                    : "Only admins can change usernames, passwords, and permissions.",
                AutoSize = true,
                Location = new Point(356, 250)
            };

            usersTab.Controls.Add(_lstUsers);
            usersTab.Controls.Add(btnNewUser);
            usersTab.Controls.Add(_btnDeleteUser);
            usersTab.Controls.Add(CreateLabel("Username", 356, 16));
            usersTab.Controls.Add(_txtAppUsername);
            usersTab.Controls.Add(CreateLabel("Password", 356, 76));
            usersTab.Controls.Add(_txtAppPassword);
            usersTab.Controls.Add(CreateLabel("Role", 356, 136));
            usersTab.Controls.Add(_cmbRole);
            usersTab.Controls.Add(btnApplyUser);
            usersTab.Controls.Add(lblUserAccess);

            if (!_allowUserManagement)
            {
                _lstUsers.Enabled = false;
                _txtAppUsername.ReadOnly = true;
                _txtAppPassword.ReadOnly = true;
                _cmbRole.Enabled = false;
                btnNewUser.Enabled = false;
                _btnDeleteUser.Enabled = false;
                btnApplyUser.Enabled = false;
            }

            Button btnSave = new()
            {
                Text = "Save",
                Location = new Point(580, 418),
                Size = new Size(75, 30)
            };
            btnSave.Click += btnSave_Click;

            Button btnCancel = new()
            {
                Text = "Cancel",
                Location = new Point(661, 418),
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
                Location = new Point(24, 420),
                Size = new Size(540, 26),
                Text = "Update settings and save when ready."
            };

            Controls.Add(lblTitle);
            Controls.Add(lblHint);
            Controls.Add(tabs);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(_lblStatus);

            AcceptButton = btnSave;
            CancelButton = allowCancel ? btnCancel : null;

            RefreshUserList();
            if (_workingCopy.Users.Count > 0)
            {
                _lstUsers.SelectedIndex = 0;
            }
        }

        private async void btnTest_Click(object? sender, EventArgs e)
        {
            if (!TryBuildDatabaseSettings(out DatabaseSettings? databaseSettings))
            {
                return;
            }

            await TryTestConnectionAsync(databaseSettings!, showSuccessMessage: true);
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            if (!TryBuildDatabaseSettings(out DatabaseSettings? databaseSettings))
            {
                return;
            }

            if (_allowUserManagement && !TryApplyCurrentUserEdits(showSuccessMessage: false))
            {
                return;
            }

            if (!ValidateUsers(_workingCopy.Users, showMessage: true))
            {
                return;
            }

            bool ok = await TryTestConnectionAsync(databaseSettings!, showSuccessMessage: false);
            if (!ok)
            {
                return;
            }

            _workingCopy.Database = databaseSettings!;
            UpdatedSettings = _workingCopy.Clone();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnNewUser_Click(object? sender, EventArgs e)
        {
            _selectedUserIndex = -1;
            _lstUsers.ClearSelected();
            _txtAppUsername.Clear();
            _txtAppPassword.Clear();
            _cmbRole.SelectedItem = "Viewer";
            _btnDeleteUser.Enabled = false;
            _txtAppUsername.Focus();
            _lblStatus.Text = "Enter the new user's details, then click Apply User.";
        }

        private void btnDeleteUser_Click(object? sender, EventArgs e)
        {
            if (_selectedUserIndex < 0 || _selectedUserIndex >= _workingCopy.Users.Count)
            {
                return;
            }

            AppUser user = _workingCopy.Users[_selectedUserIndex];
            if (MessageBox.Show(
                $"Delete user '{user.Username}'?",
                "Delete User",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            _workingCopy.Users.RemoveAt(_selectedUserIndex);
            _selectedUserIndex = -1;
            RefreshUserList();
            if (_workingCopy.Users.Count > 0)
            {
                _lstUsers.SelectedIndex = 0;
            }
            else
            {
                btnNewUser_Click(sender, e);
            }
        }

        private void btnApplyUser_Click(object? sender, EventArgs e)
        {
            TryApplyCurrentUserEdits(showSuccessMessage: true);
        }

        private void lstUsers_SelectedIndexChanged(object? sender, EventArgs e)
        {
            _selectedUserIndex = _lstUsers.SelectedIndex;
            if (_selectedUserIndex < 0 || _selectedUserIndex >= _workingCopy.Users.Count)
            {
                _btnDeleteUser.Enabled = false;
                return;
            }

            AppUser user = _workingCopy.Users[_selectedUserIndex];
            _txtAppUsername.Text = user.Username;
            _txtAppPassword.Text = user.Password;
            _cmbRole.SelectedItem = AppUser.AvailableRoles.Contains(user.Role) ? user.Role : "Viewer";
            _btnDeleteUser.Enabled = _allowUserManagement;
        }

        private bool TryApplyCurrentUserEdits(bool showSuccessMessage)
        {
            if (!_allowUserManagement)
            {
                return true;
            }

            string username = _txtAppUsername.Text.Trim();
            string password = _txtAppPassword.Text;
            string role = _cmbRole.SelectedItem?.ToString() ?? "Viewer";

            if (string.IsNullOrWhiteSpace(username))
            {
                _lblStatus.Text = "Username is required.";
                _txtAppUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                _lblStatus.Text = "Password is required.";
                _txtAppPassword.Focus();
                return false;
            }

            bool duplicateExists = _workingCopy.Users
                .Where((_, index) => index != _selectedUserIndex)
                .Any(user => string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase));

            if (duplicateExists)
            {
                _lblStatus.Text = "That username is already in use.";
                return false;
            }

            AppUser editedUser = new()
            {
                Username = username,
                Password = password,
                Role = role
            };

            if (_selectedUserIndex >= 0 && _selectedUserIndex < _workingCopy.Users.Count)
            {
                _workingCopy.Users[_selectedUserIndex] = editedUser;
            }
            else
            {
                _workingCopy.Users.Add(editedUser);
                _selectedUserIndex = _workingCopy.Users.Count - 1;
            }

            RefreshUserList();
            _lstUsers.SelectedIndex = _selectedUserIndex;
            _lblStatus.Text = showSuccessMessage ? "User settings updated." : _lblStatus.Text;
            return true;
        }

        private bool TryBuildDatabaseSettings(out DatabaseSettings? databaseSettings)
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

        private void RefreshUserList()
        {
            string? selectedUsername = _selectedUserIndex >= 0 && _selectedUserIndex < _workingCopy.Users.Count
                ? _workingCopy.Users[_selectedUserIndex].Username
                : null;

            _lstUsers.BeginUpdate();
            _lstUsers.Items.Clear();
            foreach (AppUser user in _workingCopy.Users)
            {
                _lstUsers.Items.Add($"{user.Username} ({user.Role})");
            }
            _lstUsers.EndUpdate();

            if (selectedUsername is not null)
            {
                int index = _workingCopy.Users.FindIndex(user =>
                    string.Equals(user.Username, selectedUsername, StringComparison.OrdinalIgnoreCase));
                if (index >= 0)
                {
                    _selectedUserIndex = index;
                }
            }
        }

        private bool ValidateUsers(IEnumerable<AppUser> users, bool showMessage)
        {
            List<AppUser> userList = users.ToList();

            if (userList.Count == 0)
            {
                if (showMessage)
                {
                    MessageBox.Show("At least one user account is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                return false;
            }

            if (!userList.Any(user => user.CanManageUsers))
            {
                if (showMessage)
                {
                    MessageBox.Show("At least one Admin account is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                return false;
            }

            return true;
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

        private static TextBox CreateTextBox(int x, int y, string value, int width)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 27),
                Text = value
            };
        }

        private static AppSettings NormalizeDefaults(AppSettings settings)
        {
            if (string.IsNullOrWhiteSpace(settings.Database.Server))
            {
                settings.Database.Server = "localhost";
            }

            if (settings.Database.Port == 0)
            {
                settings.Database.Port = 3306;
            }

            if (string.IsNullOrWhiteSpace(settings.Database.Database))
            {
                settings.Database.Database = "demo_students_database";
            }

            if (string.IsNullOrWhiteSpace(settings.Database.User))
            {
                settings.Database.User = "root";
            }

            if (settings.Users.Count == 0)
            {
                settings.Users.Add(new AppUser
                {
                    Username = "admin",
                    Password = "change-admin-password",
                    Role = "Admin"
                });

                settings.Users.Add(new AppUser
                {
                    Username = "viewer",
                    Password = "change-viewer-password",
                    Role = "Viewer"
                });
            }

            return settings;
        }
    }
}
