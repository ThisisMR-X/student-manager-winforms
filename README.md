# Student Manager WinForms

A desktop student management application built with Windows Forms, .NET 8, and MySQL.

It provides a clean interface for managing student records with authentication, role-based access, search and filtering, pagination, CSV export, and automatic database setup.

## Features

- Login screen with `Admin` and `Viewer` roles
- Add, edit, delete, and refresh student records
- Search across student details
- Filter by age range
- Paginated data grid
- CSV export for the current page
- Record count, status messages, and validation feedback
- Automatic database and table creation
- Created and updated timestamps for each student

## Tech Stack

- .NET 8
- Windows Forms
- MySQL
- `MySql.Data`

## Project Structure

```text
DB_Management/
|-- DB_Management.sln
|-- README.md
|-- DB_Management/
    |-- Form1.cs
    |-- LoginForm.cs
    |-- Program.cs
    |-- appsettings.json
    |-- appsettings.example.json
    |-- Models/
    |-- Services/
```

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/ThisisMR-X/student-manager-winforms.git
cd student-manager-winforms
```

### 2. Configure the application

Update [appsettings.json](/D:/akram/Desktop/Folders/Visual%20Studio%20Project/DB_Management/DB_Management/appsettings.json) with your real MySQL credentials and your preferred login passwords.

You can use [appsettings.example.json](/D:/akram/Desktop/Folders/Visual%20Studio%20Project/DB_Management/DB_Management/appsettings.example.json) as the reference template.

Example:

```json
{
  "Database": {
    "Server": "localhost",
    "Port": 3306,
    "Database": "demo_students_database",
    "User": "your_mysql_user",
    "Password": "your_mysql_password"
  },
  "Users": [
    {
      "Username": "admin",
      "Password": "change-admin-password",
      "Role": "Admin"
    },
    {
      "Username": "viewer",
      "Password": "change-viewer-password",
      "Role": "Viewer"
    }
  ]
}
```

### 3. Run the app

```bash
dotnet build
dotnet run --project .\DB_Management\DB_Management.csproj
```

## Database Notes

On startup, the application attempts to:

1. Create the configured MySQL database if it does not already exist.
2. Create the `students` table if it does not already exist.
3. Add missing columns used by the latest version of the app.

Expected table structure:

```sql
CREATE TABLE students (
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
```

## Roles

- `Admin`: can add, edit, and delete student records.
- `Viewer`: can search, filter, page through records, refresh data, and export CSV files.

## Screens Included in the App

- Login form
- Student details form
- Search and filter controls
- Student grid with paging
- Export and status actions

## Security Notes

- The repository no longer ships with real credentials.
- Replace all placeholder values in `appsettings.json` before running the app locally.
- Avoid using the MySQL `root` account for normal application access.

## Future Improvements

- Password hashing for application users
- Separate user management screen
- Better form styling and theming
- Unit tests for service logic
- Excel export and print support
