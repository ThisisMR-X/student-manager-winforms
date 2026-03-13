using DB_Management.Models;

namespace DB_Management
{
    public sealed class LoginForm : Form
    {
        private readonly IReadOnlyList<AppUser> _users;
        private readonly TextBox _txtUsername;
        private readonly TextBox _txtPassword;
        private readonly Label _lblMessage;

        public AppUser? LoggedInUser { get; private set; }

        public LoginForm(IReadOnlyList<AppUser> users)
        {
            _users = users;

            Text = "Student Manager Login";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 250);

            Label lblTitle = new()
            {
                Text = "Sign in to Student Manager",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 25)
            };

            Label lblUsername = new()
            {
                Text = "Username",
                AutoSize = true,
                Location = new Point(30, 78)
            };

            _txtUsername = new TextBox
            {
                Location = new Point(30, 100),
                Size = new Size(350, 27)
            };

            Label lblPassword = new()
            {
                Text = "Password",
                AutoSize = true,
                Location = new Point(30, 135)
            };

            _txtPassword = new TextBox
            {
                Location = new Point(30, 157),
                Size = new Size(350, 27),
                UseSystemPasswordChar = true
            };

            _lblMessage = new Label
            {
                AutoSize = true,
                ForeColor = Color.Firebrick,
                Location = new Point(30, 193)
            };

            Button btnLogin = new()
            {
                Text = "Login",
                Location = new Point(286, 210),
                Size = new Size(94, 29)
            };
            btnLogin.Click += BtnLogin_Click;

            AcceptButton = btnLogin;

            Controls.Add(lblTitle);
            Controls.Add(lblUsername);
            Controls.Add(_txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(_txtPassword);
            Controls.Add(_lblMessage);
            Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = _txtUsername.Text.Trim();
            string password = _txtPassword.Text;

            LoggedInUser = _users.FirstOrDefault(user =>
                string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase) &&
                user.Password == password);

            if (LoggedInUser is null)
            {
                _lblMessage.Text = "Invalid username or password.";
                _txtPassword.SelectAll();
                _txtPassword.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
