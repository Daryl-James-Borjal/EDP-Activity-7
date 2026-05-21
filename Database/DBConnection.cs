// Database/DBConnection.cs
// This is the PUBLIC class that handles all MySQL connections.
// Every form will use this class to talk to the database.

using System;
using MySql.Data.MySqlClient;

namespace BookstoreApp.Database
{
    public class DBConnection
    {
        // --- Database settings ---
        private static string server   = "localhost";
        private static string database = "bookstore";
        private static string user     = "root";
        private static string password = "1234";

        // Builds the connection string from the settings above
        private static string connectionString =
            $"Server={server};Database={database};Uid={user};Pwd={password};";

        // Returns a new, open connection to the database
        // Usage: using (var conn = DBConnection.GetConnection()) { ... }
        public static MySqlConnection GetConnection()
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            conn.Open();
            return conn;
        }

        // Tests if the database can be reached
        // Returns true if OK, false if something is wrong
        public static bool TestConnection()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    return conn.State == System.Data.ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
