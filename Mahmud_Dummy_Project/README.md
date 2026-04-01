# Mahmud Dummy Project - DevOps Pipeline Testing

This is a simple Razor Pages application built with .NET 8 that manages user data (names and heights) with a SQLite database.

## Features

- ? Add new users with name and height
- ? View all users in a table format
- ? Delete users
- ? Automatic database creation and migration
- ? SQLite database for easy deployment

## Project Structure

```
Mahmud_Dummy_Project/
??? Models/
?   ??? User.cs                 # User model with Name and Height
??? Data/
?   ??? ApplicationDbContext.cs # Entity Framework DbContext
??? Pages/
?   ??? Index.cshtml            # Home page
?   ??? Users.cshtml            # User management page
?   ??? Users.cshtml.cs         # User page logic
??? Migrations/                 # Database migrations
??? Program.cs                  # Application configuration
??? appsettings.json           # Configuration file
??? Mahmud_Dummy_Project.csproj # Project file

```

## Database Schema

### Users Table
| Column    | Type      | Constraints       |
|-----------|-----------|-------------------|
| Id        | INTEGER   | PRIMARY KEY       |
| Name      | TEXT(100) | NOT NULL          |
| Height    | REAL      | NOT NULL          |
| CreatedAt | DATETIME  | NOT NULL          |

## Setup Instructions

### Prerequisites
- .NET 8 SDK installed
- Visual Studio or Visual Studio Code

### Build and Run

1. **Build the project:**
   ```bash
   dotnet build
   ```

2. **The database will be automatically created on first run** when the application starts (Startup.cs includes automatic migration).

3. **Run the application:**
   ```bash
   dotnet run
   ```

4. **Access the application:**
   - Navigate to `https://localhost:7000` (or the port shown in console)
   - Click "Go to User Management" or navigate directly to `/Users`

### Database Operations

**The database is automatically created and migrated on application startup.**

If you need to manually apply migrations:

```bash
# Create a new migration (after model changes)
dotnet ef migrations add MigrationName

# Apply all pending migrations
dotnet ef database update

# Remove the last migration
dotnet ef migrations remove
```

### Running Tests

You can verify the application is working by:
1. Starting the application
2. Navigate to the Users page
3. Add a user with:
   - Name: "John Doe"
   - Height: 180.5
4. Verify the user appears in the table
5. Test delete functionality

## Configuration

Database connection string can be configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=users.db"
  }
}
```

By default, it creates a SQLite database file named `users.db` in the application root directory.

## NuGet Packages

- `Microsoft.EntityFrameworkCore.Sqlite` - Database ORM
- `Microsoft.EntityFrameworkCore.Tools` - Migration tools

## DevOps Pipeline Notes

This application is designed for DevOps pipeline testing with the following considerations:

- ? Automatic database creation on startup
- ? SQLite for portable deployment
- ? Connection string configurable via appsettings.json
- ? All necessary EF Core tools included
- ? Ready for containerization

## Troubleshooting

**Database file not created?**
- Check application logs for migration errors
- Ensure write permissions in the application directory

**Cannot add users?**
- Verify Name field is not empty
- Ensure Height is a positive number

**Port already in use?**
- The application uses HTTPS on port 7000 and HTTP on port 5000
- Modify `launchSettings.json` if needed
