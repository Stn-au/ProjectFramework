// This is a simple script to manually create the SQLite database
// You can run this in the Package Manager Console or create a simple console app

using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace ProjectFramework.Web
{
    public class DatabaseCreatorScript
    {
        public static void CreateDatabase()
        {
            try
            {
                string dbPath = "App_Data/PFDatabase.db";
                
                // Ensure the directory exists
                var directory = Path.GetDirectoryName(dbPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Create the database file and initialize with schema
                using (var connection = new SqliteConnection($"Data Source={dbPath}"))
                {
                    connection.Open();

                    // Read and execute the SQLite schema script
                    var schemaScript = GetSchemaScript();
                    using (var command = new SqliteCommand(schemaScript, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                Console.WriteLine($"SQLite database created successfully at: {dbPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating SQLite database: {ex.Message}");
                throw;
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
