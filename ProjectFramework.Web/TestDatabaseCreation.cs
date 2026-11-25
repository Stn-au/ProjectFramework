using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace ProjectFramework.Web
{
    public class TestDatabaseCreation
    {
        public static void TestCreateDatabase()
        {
            try
            {
                Console.WriteLine("Testing SQLite Database Creation...");
                Console.WriteLine($"Current Directory: {Directory.GetCurrentDirectory()}");
                
                // Test the exact path from configuration
                string dbPath = "App_Data/PFDatabase.db";
                Console.WriteLine($"Target Database Path: {dbPath}");
                
                // Check if App_Data directory exists
                var appDataDir = Path.GetDirectoryName(dbPath);
                Console.WriteLine($"App_Data Directory: {appDataDir}");
                Console.WriteLine($"App_Data Directory Exists: {Directory.Exists(appDataDir)}");
                
                // Create App_Data directory if it doesn't exist
                if (!string.IsNullOrEmpty(appDataDir) && !Directory.Exists(appDataDir))
                {
                    Directory.CreateDirectory(appDataDir);
                    Console.WriteLine($"Created directory: {appDataDir}");
                }
                
                // Check if database file already exists
                Console.WriteLine($"Database File Exists: {File.Exists(dbPath)}");
                
                // Try to create the database
                if (!File.Exists(dbPath))
                {
                    Console.WriteLine("Creating SQLite database...");
                    CreateDatabase(dbPath);
                    Console.WriteLine($"SQLite database created successfully at: {dbPath}");
                }
                else
                {
                    Console.WriteLine("Database already exists!");
                }
                
                // Verify the file was created
                Console.WriteLine($"Database File Exists After Creation: {File.Exists(dbPath)}");
                if (File.Exists(dbPath))
                {
                    var fileInfo = new FileInfo(dbPath);
                    Console.WriteLine($"Database File Size: {fileInfo.Length} bytes");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
        }
        
        private static void CreateDatabase(string dbPath)
        {
            // Create the database file and initialize with schema
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                Console.WriteLine("SQLite connection opened successfully");

                // Read and execute the SQLite schema script
                var schemaScript = GetSchemaScript();
                Console.WriteLine($"Schema script length: {schemaScript.Length} characters");
                
                using (var command = new SqliteCommand(schemaScript, connection))
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("Schema script executed successfully");
                }
            }
        }

        private static string GetSchemaScript()
        {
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
