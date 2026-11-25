using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.IO;

namespace ProjectFramework.Web.Services
{
    public class DatabaseInitializationService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<DatabaseInitializationService> _logger;

        public DatabaseInitializationService(IConfiguration configuration, ILogger<DatabaseInitializationService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public void InitializeDatabase()
        {
            try
            {
                _logger.LogInformation("Starting database initialization...");
                
                var connectionString = _configuration.GetConnectionString("PFConnStr");
                if (string.IsNullOrEmpty(connectionString))
                {
                    _logger.LogError("Connection string 'PFConnStr' is not configured");
                    return;
                }
                _logger.LogInformation($"Connection string: {connectionString}");

                // Extract database file path from connection string
                var dbPath = ExtractDatabasePath(connectionString);
                if (string.IsNullOrEmpty(dbPath))
                {
                    _logger.LogError("Could not extract database path from connection string");
                    return;
                }
                _logger.LogInformation($"Extracted database path: {dbPath}");
                
                // Convert relative path to absolute path if needed
                var absoluteDbPath = Path.IsPathRooted(dbPath) ? dbPath : Path.GetFullPath(dbPath);
                _logger.LogInformation($"Absolute database path: {absoluteDbPath}");
                
                // Also try to resolve relative to content root if Path.GetFullPath doesn't work
                if (!File.Exists(absoluteDbPath) && !Path.IsPathRooted(dbPath))
                {
                    var contentRootPath = Path.GetFullPath(".");
                    var alternativePath = Path.Combine(contentRootPath, dbPath);
                    _logger.LogInformation($"Alternative path using content root: {alternativePath}");
                    _logger.LogInformation($"Alternative path exists: {File.Exists(alternativePath)}");
                }

                // Ensure App_Data directory exists
                var appDataDir = Path.GetDirectoryName(absoluteDbPath);
                if (!string.IsNullOrEmpty(appDataDir) && !Directory.Exists(appDataDir))
                {
                    Directory.CreateDirectory(appDataDir);
                    _logger.LogInformation($"Created directory: {appDataDir}");
                }

                // Create database if it doesn't exist
                if (!File.Exists(absoluteDbPath))
                {
                    _logger.LogInformation("Database file does not exist, creating new database...");
                    CreateDatabase(absoluteDbPath);
                    _logger.LogInformation($"SQLite database created at: {absoluteDbPath}");
                }
                else
                {
                    _logger.LogInformation($"SQLite database already exists at: {absoluteDbPath}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during database initialization");
                throw;
            }
        }

        private string ExtractDatabasePath(string connectionString)
        {
            // Parse connection string to extract Data Source or Filename
            var parts = connectionString.Split(';');
            foreach (var part in parts)
            {
                var trimmedPart = part.Trim();
                if (trimmedPart.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
                {
                    return trimmedPart.Substring("Data Source=".Length).Trim();
                }
                if (trimmedPart.StartsWith("Filename=", StringComparison.OrdinalIgnoreCase))
                {
                    return trimmedPart.Substring("Filename=".Length).Trim();
                }
            }
            return null;
        }

        private void CreateDatabase(string dbPath)
        {
            try
            {
                _logger.LogInformation($"Creating SQLite database at: {dbPath}");
                
                // Create the database file and initialize with schema
                using (var connection = new SqliteConnection($"Data Source={dbPath}"))
                {
                    connection.Open();
                    _logger.LogInformation("SQLite connection opened successfully");

                    // Read and execute the SQLite schema script
                    var schemaScript = GetSchemaScript();
                    _logger.LogInformation($"Schema script length: {schemaScript.Length} characters");
                    
                    using (var command = new SqliteCommand(schemaScript, connection))
                    {
                        command.ExecuteNonQuery();
                        _logger.LogInformation("Schema script executed successfully");
                    }
                }
                
                // Verify the file was created
                if (File.Exists(dbPath))
                {
                    var fileInfo = new FileInfo(dbPath);
                    _logger.LogInformation($"Database file created successfully. Size: {fileInfo.Length} bytes");
                }
                else
                {
                    _logger.LogError("Database file was not created despite successful execution");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating database at {dbPath}");
                throw;
            }
        }

        private string GetSchemaScript()
        {
            // This is the SQLite schema script content
            return @"
-- SQLite Database Script for ProjectFramework
-- This script creates the same tables as the MySQL version but with SQLite-compatible syntax

-- Table structure for table 'settings_tb'
DROP TABLE IF EXISTS settings_tb;

CREATE TABLE settings_tb (
  ID INTEGER PRIMARY KEY AUTOINCREMENT,
  SettingsKey VARCHAR(50),
  SettingsValue TEXT,
  Reserved1 TEXT
);

CREATE INDEX idx_settings_key ON settings_tb(SettingsKey);

-- Insert sample data for settings_tb
INSERT INTO settings_tb (SettingsKey, SettingsValue, Reserved1) VALUES ('MainHeading', 'ASP.NET Project Framework', NULL);
INSERT INTO settings_tb (SettingsKey, SettingsValue, Reserved1) VALUES ('MainDesc', 'ASP.NET is a free web framework for building great Web sites and Web applications using HTML, CSS, and JavaScript. This information is taken from settings_tb , MainDesc Key.', NULL);
INSERT INTO settings_tb (SettingsKey, SettingsValue, Reserved1) VALUES ('AppName', 'App Name ', NULL);
INSERT INTO settings_tb (SettingsKey, SettingsValue, Reserved1) VALUES ('EnableMobAuth', 'False', NULL);

-- Table structure for table 'user_info_tb'
DROP TABLE IF EXISTS user_info_tb;

CREATE TABLE user_info_tb (
  ID INTEGER PRIMARY KEY AUTOINCREMENT,
  FirstName VARCHAR(50),
  LastName VARCHAR(50),
  UserName VARCHAR(100),
  Email VARCHAR(100),
  PhoneNo VARCHAR(50),
  Address TEXT,
  Password VARCHAR(50),
  Role VARCHAR(15),
  OrgID INTEGER DEFAULT 0,
  AdditionalUserInfo TEXT,
  Reserved1 TEXT
);

CREATE INDEX idx_user_orgid ON user_info_tb(OrgID);

-- Insert sample data for user_info_tb
INSERT INTO user_info_tb (FirstName, LastName, UserName, Email, PhoneNo, Address, Password, Role, OrgID, AdditionalUserInfo, Reserved1) 
VALUES ('Site', 'Admin', 'admin', 'admin@yourcompany.com', '9853536855', 'Pala | Kerala | India', 'aLbQNeqrkDA=', 'Admin', NULL, NULL, NULL);
";
        }
    }
}
