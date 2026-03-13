namespace DB_Management.Models
{
    public sealed class AppSettings
    {
        public DatabaseSettings Database { get; set; } = new();

        public List<AppUser> Users { get; set; } = new();

        public AppSettings Clone()
        {
            return new AppSettings
            {
                Database = Database.Clone(),
                Users = Users.Select(user => user.Clone()).ToList()
            };
        }
    }

    public sealed class DatabaseSettings
    {
        public string Server { get; set; } = "localhost";

        public uint Port { get; set; } = 3306;

        public string Database { get; set; } = "demo_students_database";

        public string User { get; set; } = "root";

        public string Password { get; set; } = string.Empty;

        public DatabaseSettings Clone()
        {
            return new DatabaseSettings
            {
                Server = Server,
                Port = Port,
                Database = Database,
                User = User,
                Password = Password
            };
        }
    }

    public sealed class AppUser
    {
        public static readonly string[] AvailableRoles = ["Admin", "Editor", "Viewer"];

        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "Viewer";

        public bool CanManageStudents =>
            string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(Role, "Editor", StringComparison.OrdinalIgnoreCase);

        public bool CanManageUsers =>
            string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);

        public AppUser Clone()
        {
            return new AppUser
            {
                Username = Username,
                Password = Password,
                Role = Role
            };
        }
    }
}
