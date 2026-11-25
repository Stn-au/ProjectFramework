using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProjectFramework.BLL.Utils;
using System;

namespace ProjectFramework.Web.Services
{
    public class DatabaseConfigurationService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<DatabaseConfigurationService> _logger;
        private readonly DatabaseType _defaultDatabaseType;

        public DatabaseConfigurationService(IConfiguration configuration, ILogger<DatabaseConfigurationService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _defaultDatabaseType = DatabaseType.SQLite; // Default to SQLite for cross-platform compatibility
        }

        public void ConfigureDatabase(DatabaseType? databaseType = null)
        {
            try
            {
                var selectedType = databaseType ?? _defaultDatabaseType;
                string connectionString;

                switch (selectedType)
                {
                    case DatabaseType.SQLite:
                        connectionString = _configuration.GetConnectionString("PFConnStr");
                        if (string.IsNullOrEmpty(connectionString))
                        {
                            throw new InvalidOperationException("SQLite connection string not found in configuration");
                        }
                        DatabaseUtils.SetConnectionString(connectionString, DatabaseType.SQLite);
                        _logger.LogInformation("Database configured for SQLite");
                        break;

                    case DatabaseType.MySQL_ODBC:
                        connectionString = _configuration.GetConnectionString("PFConnStr_MySQL");
                        if (string.IsNullOrEmpty(connectionString))
                        {
                            throw new InvalidOperationException("MySQL ODBC connection string not found in configuration");
                        }
                        DatabaseUtils.SetConnectionString(connectionString, DatabaseType.MySQL_ODBC);
                        _logger.LogInformation("Database configured for MySQL ODBC");
                        break;

                    default:
                        throw new NotSupportedException($"Database type {selectedType} is not supported");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error configuring database");
                throw;
            }
        }

        public void ConfigureDatabaseFromConfig()
        {
            try
            {
                // Auto-detect database type from configuration and configure
                var connectionString = _configuration.GetConnectionString("PFConnStr");
                if (!string.IsNullOrEmpty(connectionString))
                {
                    // Auto-detect database type based on connection string
                    if (connectionString.Contains("Data Source=") || connectionString.Contains("Filename="))
                    {
                        DatabaseUtils.SetConnectionString(connectionString, DatabaseType.SQLite);
                        _logger.LogInformation("Database configured automatically for SQLite from configuration");
                    }
                    else if (connectionString.Contains("ODBC") || connectionString.Contains("odbc") || connectionString.Contains("dsn"))
                    {
                        DatabaseUtils.SetConnectionString(connectionString, DatabaseType.MySQL_ODBC);
                        _logger.LogInformation("Database configured automatically for MySQL ODBC from configuration");
                    }
                    
                }
                else
                {
                    throw new InvalidOperationException("No connection string found in configuration");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error configuring database from configuration, falling back to default");
                // Fall back to default configuration
                ConfigureDatabase();
            }
        }

        public DatabaseType GetCurrentDatabaseType()
        {
            return DatabaseUtils.GetCurrentDatabaseType();
        }

        public string GetCurrentConnectionString()
        {
            return DatabaseUtils.m_strConnectionString;
        }
    }
}
