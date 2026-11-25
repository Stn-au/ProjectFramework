using System;
using System.Data;
using System.Data.OleDb;
using System.Data.Odbc;
using Microsoft.Data.Sqlite;
using System.Runtime.Versioning;


namespace ProjectFramework.BLL.Utils
{
    public enum DatabaseType
    {
        SQLite,
        MySQL_ODBC
    }

    public class DatabaseUtils
    {
        private static OdbcConnection m_ProductConnectionODBC = new OdbcConnection();
        private static SqliteConnection m_SqliteConnection = new SqliteConnection();
        private static DatabaseType m_DatabaseType = DatabaseType.SQLite;
        public static string m_strConnectionString = string.Empty;
        private string m_strErrorMessage;

        public DatabaseUtils()
        {
            m_strErrorMessage = String.Empty;
        }

        public string GetErrorMessage()
        {
            return m_strErrorMessage;
        }

        public static void SetConnectionString(string strConnectionString, DatabaseType databaseType = DatabaseType.SQLite)
        {
            m_strConnectionString = strConnectionString;
            m_DatabaseType = databaseType;

            Console.WriteLine($"DEBUG: Setting connection string for {databaseType}: {strConnectionString}");

            switch (databaseType)
            {
                case DatabaseType.SQLite:
                    m_SqliteConnection.ConnectionString = strConnectionString;
                    Console.WriteLine($"DEBUG: SQLite connection string set: {m_SqliteConnection.ConnectionString}");
                    break;
                case DatabaseType.MySQL_ODBC:
                    m_ProductConnectionODBC.ConnectionString = strConnectionString;
                    break;
                
            }
        }

        public bool ExceuteQuery(string strQuery)
        {
            switch (m_DatabaseType)
            {
                case DatabaseType.SQLite:
                    return ExecuteSQLiteQuery(strQuery);
                case DatabaseType.MySQL_ODBC:
                    return ExecuteODBCQuery(strQuery);
               
                default:
                    throw new NotSupportedException($"Database type {m_DatabaseType} is not supported.");
            }
        }

        public DataSet GetRecords(string strTableName, string strQuery)
        {
            switch (m_DatabaseType)
            {
                case DatabaseType.SQLite:
                    return GetSQLiteRecords(strTableName, strQuery);
                case DatabaseType.MySQL_ODBC:
                    return GetODBCRecords(strTableName, strQuery);
                default:
                    throw new NotSupportedException($"Database type {m_DatabaseType} is not supported.");
            }
        }

        private bool ExecuteSQLiteQuery(string strQuery)
        {
            try
            {
                // Use the static connection object
                if (m_SqliteConnection.State != ConnectionState.Open)
                {
                    m_SqliteConnection.Open();
                }
                
                using (var cmd = new SqliteCommand(strQuery, m_SqliteConnection))
                {
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                m_strErrorMessage = ex.Message;
                return false;
            }
            finally
            {
                if (m_SqliteConnection.State == ConnectionState.Open)
                {
                    m_SqliteConnection.Close();
                }
            }
        }

        private bool ExecuteODBCQuery(string strQuery)
        {
            try
            {
                // Use the static connection object
                if (m_ProductConnectionODBC.State != ConnectionState.Open)
                {
                    m_ProductConnectionODBC.Open();
                }
                
                using (var cmd = new OdbcCommand(strQuery, m_ProductConnectionODBC))
                {
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                m_strErrorMessage = ex.Message;
                return false;
            }
            finally
            {
                if (m_ProductConnectionODBC.State == ConnectionState.Open)
                {
                    m_ProductConnectionODBC.Close();
                }
            }
        }

        
        private DataSet GetSQLiteRecords(string strTableName, string strQuery)
        {
            var ds = new DataSet();
            try
            {
                Console.WriteLine($"DEBUG: Executing SQLite query: {strQuery}");
                Console.WriteLine($"DEBUG: Current SQLite connection string: {m_SqliteConnection.ConnectionString}");
                Console.WriteLine($"DEBUG: Current SQLite connection state: {m_SqliteConnection.State}");
                
                // Use the static connection object
                if (m_SqliteConnection.State != ConnectionState.Open)
                {
                    Console.WriteLine("DEBUG: Opening SQLite connection...");
                    m_SqliteConnection.Open();
                    Console.WriteLine("DEBUG: SQLite connection opened successfully");
                }
                
                using (var command = new SqliteCommand(strQuery, m_SqliteConnection))
                {
                    Console.WriteLine("DEBUG: Executing SQLite command...");
                    using (var reader = command.ExecuteReader())
                    {
                        var dt = new DataTable(strTableName);
                        dt.Load(reader);
                        ds.Tables.Add(dt);
                        Console.WriteLine($"DEBUG: SQLite query executed successfully. Rows returned: {dt.Rows.Count}");
                    }
                }
            }
            catch (Exception ex)
            {
                m_strErrorMessage = $"ERROR in GetSQLiteRecords: {ex.Message}";
                Console.WriteLine($"ERROR in GetSQLiteRecords: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                
                // Check connection state
                if (m_SqliteConnection.State == ConnectionState.Open)
                {
                    Console.WriteLine("DEBUG: SQLite connection is open");
                }
                else
                {
                    Console.WriteLine($"DEBUG: SQLite connection state: {m_SqliteConnection.State}");
                }
                
                throw;
            }
            finally
            {
                if (m_SqliteConnection.State == ConnectionState.Open)
                {
                    Console.WriteLine("DEBUG: Closing SQLite connection...");
                    m_SqliteConnection.Close();
                    Console.WriteLine("DEBUG: SQLite connection closed");
                }
            }
            return ds;
        }

        private DataSet GetODBCRecords(string strTableName, string strQuery)
        {
            var ds = new DataSet();
            try
            {
                // Use the static connection object
                if (m_ProductConnectionODBC.State != ConnectionState.Open)
                {
                    m_ProductConnectionODBC.Open();
                }
                
                using (var da = new OdbcDataAdapter(strQuery, m_ProductConnectionODBC))
                {
                    da.Fill(ds, strTableName);
                }
            }
            catch (Exception ex)
            {
                m_strErrorMessage = ex.Message;
            }
            finally
            {
                if (m_ProductConnectionODBC.State == ConnectionState.Open)
                {
                    m_ProductConnectionODBC.Close();
                }
            }
            return ds;
        }

        
        public static DatabaseType GetCurrentDatabaseType()
        {
            return m_DatabaseType;
        }

        public void Dispose()
        {
            if (m_SqliteConnection.State == ConnectionState.Open)
                m_SqliteConnection.Close();
            if (m_ProductConnectionODBC.State == ConnectionState.Open)
                m_ProductConnectionODBC.Close();
            
        }
    }
}
