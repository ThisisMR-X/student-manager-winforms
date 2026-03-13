using DB_Management.Models;
using MySql.Data.MySqlClient;

namespace DB_Management.Services
{
    public sealed class StudentRepository
    {
        private readonly DatabaseSettings _settings;
        private bool _schemaReady;

        public StudentRepository(DatabaseSettings settings)
        {
            _settings = settings;
        }

        public async Task TestConnectionAsync()
        {
            MySqlConnectionStringBuilder builder = CreateConnectionStringBuilder(includeDatabase: false);
            await using MySqlConnection connection = new(builder.ConnectionString);
            await connection.OpenAsync();
        }

        public async Task EnsureSchemaAsync()
        {
            if (_schemaReady)
            {
                return;
            }

            MySqlConnectionStringBuilder serverBuilder = CreateConnectionStringBuilder(includeDatabase: false);
            await using (MySqlConnection serverConnection = new(serverBuilder.ConnectionString))
            {
                await serverConnection.OpenAsync();

                await using MySqlCommand createDatabase = new(
                    $"CREATE DATABASE IF NOT EXISTS `{_settings.Database}`;",
                    serverConnection);
                await createDatabase.ExecuteNonQueryAsync();
            }

            await using MySqlConnection dbConnection = CreateConnection();
            await dbConnection.OpenAsync();

            string createTableSql = """
                CREATE TABLE IF NOT EXISTS students (
                    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    name VARCHAR(100) NOT NULL,
                    age INT NOT NULL,
                    email VARCHAR(150) NULL,
                    phone VARCHAR(50) NULL,
                    department VARCHAR(100) NULL,
                    grade VARCHAR(20) NULL,
                    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
                );
                """;

            await using (MySqlCommand createTable = new(createTableSql, dbConnection))
            {
                await createTable.ExecuteNonQueryAsync();
            }

            await EnsureColumnAsync(dbConnection, "email", "ALTER TABLE students ADD COLUMN email VARCHAR(150) NULL AFTER age;");
            await EnsureColumnAsync(dbConnection, "phone", "ALTER TABLE students ADD COLUMN phone VARCHAR(50) NULL AFTER email;");
            await EnsureColumnAsync(dbConnection, "department", "ALTER TABLE students ADD COLUMN department VARCHAR(100) NULL AFTER phone;");
            await EnsureColumnAsync(dbConnection, "grade", "ALTER TABLE students ADD COLUMN grade VARCHAR(20) NULL AFTER department;");
            await EnsureColumnAsync(dbConnection, "created_at", "ALTER TABLE students ADD COLUMN created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP AFTER grade;");
            await EnsureColumnAsync(dbConnection, "updated_at", "ALTER TABLE students ADD COLUMN updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP AFTER created_at;");

            _schemaReady = true;
        }

        public async Task<PagedResult<Student>> GetStudentsAsync(
            string? searchText,
            int? minAge,
            int? maxAge,
            int pageNumber,
            int pageSize)
        {
            await EnsureSchemaAsync();

            string whereClause = BuildWhereClause(searchText, minAge, maxAge);

            await using MySqlConnection connection = CreateConnection();
            await connection.OpenAsync();

            string countSql = $"SELECT COUNT(*) FROM students {whereClause};";
            await using MySqlCommand countCommand = new(countSql, connection);
            AddFilterParameters(countCommand, searchText, minAge, maxAge);
            int totalCount = Convert.ToInt32(await countCommand.ExecuteScalarAsync());

            int offset = (pageNumber - 1) * pageSize;
            string dataSql = $"""
                SELECT id, name, age, email, phone, department, grade, created_at, updated_at
                FROM students
                {whereClause}
                ORDER BY id DESC
                LIMIT @limit OFFSET @offset;
                """;

            await using MySqlCommand dataCommand = new(dataSql, connection);
            AddFilterParameters(dataCommand, searchText, minAge, maxAge);
            dataCommand.Parameters.AddWithValue("@limit", pageSize);
            dataCommand.Parameters.AddWithValue("@offset", offset);

            List<Student> students = new();
            await using MySqlDataReader reader = (MySqlDataReader)await dataCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                students.Add(new Student
                {
                    Id = reader.GetInt32("id"),
                    Name = reader.GetString("name"),
                    Age = reader.GetInt32("age"),
                    Email = GetNullableString(reader, "email"),
                    Phone = GetNullableString(reader, "phone"),
                    Department = GetNullableString(reader, "department"),
                    Grade = GetNullableString(reader, "grade"),
                    CreatedAt = reader.GetDateTime("created_at"),
                    UpdatedAt = reader.GetDateTime("updated_at")
                });
            }

            return new PagedResult<Student>
            {
                Items = students,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<int> AddStudentAsync(Student student)
        {
            await EnsureSchemaAsync();

            const string sql = """
                INSERT INTO students (name, age, email, phone, department, grade)
                VALUES (@name, @age, @email, @phone, @department, @grade);
                SELECT LAST_INSERT_ID();
                """;

            await using MySqlConnection connection = CreateConnection();
            await connection.OpenAsync();

            await using MySqlCommand command = new(sql, connection);
            AddStudentParameters(command, student);

            object? result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task UpdateStudentAsync(Student student)
        {
            await EnsureSchemaAsync();

            const string sql = """
                UPDATE students
                SET name = @name,
                    age = @age,
                    email = @email,
                    phone = @phone,
                    department = @department,
                    grade = @grade
                WHERE id = @id;
                """;

            await using MySqlConnection connection = CreateConnection();
            await connection.OpenAsync();

            await using MySqlCommand command = new(sql, connection);
            AddStudentParameters(command, student);
            command.Parameters.AddWithValue("@id", student.Id);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteStudentAsync(int studentId)
        {
            await EnsureSchemaAsync();

            const string sql = "DELETE FROM students WHERE id = @id;";

            await using MySqlConnection connection = CreateConnection();
            await connection.OpenAsync();

            await using MySqlCommand command = new(sql, connection);
            command.Parameters.AddWithValue("@id", studentId);
            await command.ExecuteNonQueryAsync();
        }

        private MySqlConnection CreateConnection()
        {
            return new MySqlConnection(CreateConnectionStringBuilder(includeDatabase: true).ConnectionString);
        }

        private MySqlConnectionStringBuilder CreateConnectionStringBuilder(bool includeDatabase)
        {
            return new MySqlConnectionStringBuilder
            {
                Server = _settings.Server,
                Port = _settings.Port,
                UserID = _settings.User,
                Password = _settings.Password,
                Database = includeDatabase ? _settings.Database : string.Empty,
                AllowUserVariables = true
            };
        }

        private static async Task EnsureColumnAsync(MySqlConnection connection, string columnName, string alterSql)
        {
            const string existsSql = """
                SELECT COUNT(*)
                FROM information_schema.columns
                WHERE table_schema = DATABASE()
                  AND table_name = 'students'
                  AND column_name = @columnName;
                """;

            await using MySqlCommand existsCommand = new(existsSql, connection);
            existsCommand.Parameters.AddWithValue("@columnName", columnName);
            int count = Convert.ToInt32(await existsCommand.ExecuteScalarAsync());
            if (count > 0)
            {
                return;
            }

            await using MySqlCommand alterCommand = new(alterSql, connection);
            await alterCommand.ExecuteNonQueryAsync();
        }

        private static string BuildWhereClause(string? searchText, int? minAge, int? maxAge)
        {
            List<string> filters = new();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filters.Add("(name LIKE @searchText OR email LIKE @searchText OR department LIKE @searchText OR phone LIKE @searchText OR grade LIKE @searchText)");
            }

            if (minAge.HasValue)
            {
                filters.Add("age >= @minAge");
            }

            if (maxAge.HasValue)
            {
                filters.Add("age <= @maxAge");
            }

            return filters.Count == 0
                ? string.Empty
                : $"WHERE {string.Join(" AND ", filters)}";
        }

        private static void AddFilterParameters(MySqlCommand command, string? searchText, int? minAge, int? maxAge)
        {
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                command.Parameters.AddWithValue("@searchText", $"%{searchText.Trim()}%");
            }

            if (minAge.HasValue)
            {
                command.Parameters.AddWithValue("@minAge", minAge.Value);
            }

            if (maxAge.HasValue)
            {
                command.Parameters.AddWithValue("@maxAge", maxAge.Value);
            }
        }

        private static void AddStudentParameters(MySqlCommand command, Student student)
        {
            command.Parameters.AddWithValue("@name", student.Name.Trim());
            command.Parameters.AddWithValue("@age", student.Age);
            command.Parameters.AddWithValue("@email", NullIfWhiteSpace(student.Email));
            command.Parameters.AddWithValue("@phone", NullIfWhiteSpace(student.Phone));
            command.Parameters.AddWithValue("@department", NullIfWhiteSpace(student.Department));
            command.Parameters.AddWithValue("@grade", NullIfWhiteSpace(student.Grade));
        }

        private static object NullIfWhiteSpace(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
        }

        private static string GetNullableString(MySqlDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
        }
    }
}
