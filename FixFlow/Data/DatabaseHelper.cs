using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace FixFlow
{
    public static class DatabaseHelper
    {
        private static readonly string DatabasePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FixFlow.db");

        public static SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection($"Data Source={DatabasePath}");
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();

            return connection;
        }

        public static void InitializeDatabase()
        {
            string schemaPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "schema.sql");
            if (!File.Exists(schemaPath))
                throw new FileNotFoundException("schema.sql was not found. Set it to Copy to Output Directory.", schemaPath);

            string sql = File.ReadAllText(schemaPath);
            using var connection = GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
    }
}
