# SQLite Support for ProjectFramework.Web

This document describes the new SQLite support that has been added to ProjectFramework.Web, making it cross-platform compatible while maintaining existing MySQL ODBC support.

## Overview

ProjectFramework.Web now supports multiple database types:
- **SQLite** (Default) - Cross-platform, file-based database
- **MySQL ODBC** - Traditional MySQL database via ODBC driver
- **OLEDB** - Windows-specific database access

## Features

### 1. Cross-Platform Compatibility
- SQLite works on Windows, macOS, and Linux
- No additional database drivers required for SQLite
- Perfect for development and small applications

### 2. Automatic Database Initialization
- SQLite database is automatically created on first run
- Database schema is automatically applied
- Sample data is pre-populated

### 3. Runtime Database Switching
- Switch between database types without restarting the application
- Test database connections in real-time
- Maintain different connection strings for each database type

## Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "PFConnStr": "Data Source=App_Data/PFDatabase.db",
    "PFConnStr_MySQL": "DRIVER={MySQL ODBC 5.1 Driver}; SERVER=127.0.0.1; PORT=3306; DATABASE=pfdatabase; USER=root; PASSWORD=admin123; OPTION=0;"
  }
}
```

- `PFConnStr` - SQLite connection string (default)
- `PFConnStr_MySQL` - MySQL ODBC connection string (commented out)

### Database Files
- **SQLite**: `App_Data/PFDatabase.db`
- **MySQL**: Uses existing MySQL server
- **Schema Scripts**: 
  - `App_Data/PFDatabase.sql` (MySQL)
  - `App_Data/PFDatabase_SQLite.sql` (SQLite)

## Usage

### 1. Default Behavior
- Application starts with SQLite by default
- Database is automatically created if it doesn't exist
- No additional configuration required

### 2. Switching Database Types
- Navigate to `/Database` in the web application
- Use the interface to switch between database types
- Test connections before switching

### 3. Programmatic Usage
```csharp
// Configure for SQLite
DatabaseUtils.SetConnectionString("Data Source=App_Data/PFDatabase.db", DatabaseType.SQLite);

// Configure for MySQL ODBC
DatabaseUtils.SetConnectionString("DRIVER={MySQL ODBC 5.1 Driver};...", DatabaseType.MySQL_ODBC);
```

## Architecture

### Services
- `DatabaseInitializationService` - Creates and initializes SQLite database
- `DatabaseConfigurationService` - Manages database type switching

### Controllers
- `DatabaseController` - Web interface for database management

### Data Access Layer
- `DatabaseUtils` - Enhanced to support multiple database types
- Automatic connection type detection
- Unified API for all database types

## Migration from MySQL

### 1. Automatic Migration
- SQLite database is created with the same schema
- Sample data is automatically populated
- No manual migration required

### 2. Data Compatibility
- All existing data structures are preserved
- SQL queries work across both database types
- No code changes required in business logic

## Benefits

### For Development
- No database server setup required
- Instant database creation
- Cross-platform development support

### For Production
- Choose the appropriate database type
- MySQL for high-concurrency scenarios
- SQLite for simple applications

### For Deployment
- SQLite: Single file deployment
- MySQL: Traditional client-server architecture
- Easy switching between environments

## Troubleshooting

### Common Issues

1. **SQLite Database Not Created**
   - Check App_Data folder permissions
   - Verify connection string format
   - Check application logs for errors

2. **MySQL Connection Failed**
   - Verify MySQL server is running
   - Check ODBC driver installation
   - Validate connection string parameters

3. **Database Switching Issues**
   - Ensure all connection strings are configured
   - Check application logs for errors
   - Verify database permissions

### Logging
- Database operations are logged
- Connection errors are captured
- Switch operations are tracked

## Future Enhancements

- Database migration tools
- Connection pooling for SQLite
- Performance monitoring
- Backup and restore functionality
- Additional database type support

## Dependencies

### NuGet Packages
- `Microsoft.Data.Sqlite` - SQLite support
- `System.Data.Odbc` - MySQL ODBC support
- `System.Data.OleDb` - OLEDB support

### System Requirements
- .NET 8.0 or later
- No additional database drivers for SQLite
- MySQL ODBC driver for MySQL support (Windows only)
