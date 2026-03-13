# DB Management

`DB Management` is now a WinForms student-management app for MySQL with:

- login and role-based access (`Admin` and `Viewer`)
- add, update, delete, refresh, and search
- age filters and paging
- CSV export
- record count and status feedback
- automatic database and table setup
- timestamps for `CreatedAt` and `UpdatedAt`

## Tech Stack

- .NET 8 Windows Forms
- MySQL
- `MySql.Data`

## Default Login Accounts

These are stored in [appsettings.json](/D:/akram/Desktop/Folders/Visual%20Studio%20Project/DB_Management/DB_Management/appsettings.json):

- `admin` / `admin123`
- `viewer` / `viewer123`

Change them before real use.

## Database Setup

Update the database section in [appsettings.json](/D:/akram/Desktop/Folders/Visual%20Studio%20Project/DB_Management/DB_Management/appsettings.json):

```json
"Database": {
  "Server": "localhost",
  "Port": 3306,
  "Database": "demo_students_database",
  "User": "app_user",
  "Password": "change-me"
}
```

The app will try to:

1. create the database if it does not exist
2. create the `students` table if it does not exist
3. add missing columns for newer versions of the app

## Students Table

The app expects this schema:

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

## Notes

- `Viewer` users can search, refresh, page, and export, but cannot change data.
- `Admin` users can create, edit, and delete students.
- Connection details are no longer hardcoded in C# source.
