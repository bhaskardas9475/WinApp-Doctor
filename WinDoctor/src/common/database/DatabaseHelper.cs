using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using Windows.Storage;

namespace WinDoctor.src.common.database
{
    public static class DatabaseHelper
    {
        private static readonly string DatabasePath =
            System.IO.Path.Combine(ApplicationData.Current.LocalFolder.Path, "windoctor.db");

        private static readonly string ConnectionString = $"Data Source={DatabasePath}";

        public static SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        public static void Initialize()
        {
            Execute(
                @"CREATE TABLE IF NOT EXISTS Patients (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Mobile TEXT NOT NULL,
                    Gender TEXT NOT NULL,
                    Dob TEXT NOT NULL,
                    WeightKg REAL NOT NULL,
                    KnownAllergies TEXT,
                    Comments TEXT
                );

                CREATE TABLE IF NOT EXISTS Medicines (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    DrugName TEXT NOT NULL,
                    Strength TEXT NOT NULL,
                    Timing TEXT NOT NULL,
                    Form TEXT NOT NULL,
                    DosageInstruction TEXT
                );

                CREATE TABLE IF NOT EXISTS Tests (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TestName TEXT NOT NULL,
                    Instruction TEXT,
                    Urgency TEXT NOT NULL
                );");
        }

        public static int Execute(string sql, params SqliteParameter[] parameters)
        {
            using var connection = GetConnection();
            using var command = CreateCommand(connection, sql, parameters);
            return command.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string sql, params SqliteParameter[] parameters)
        {
            using var connection = GetConnection();
            using var command = CreateCommand(connection, sql, parameters);
            return command.ExecuteScalar();
        }

        public static List<T> Query<T>(
            string sql,
            Func<SqliteDataReader, T> map,
            params SqliteParameter[] parameters)
        {
            using var connection = GetConnection();
            using var command = CreateCommand(connection, sql, parameters);
            using var reader = command.ExecuteReader();

            var results = new List<T>();
            while (reader.Read())
            {
                results.Add(map(reader));
            }

            return results;
        }

        private static SqliteCommand CreateCommand(
            SqliteConnection connection,
            string sql,
            params SqliteParameter[] parameters)
        {
            var command = connection.CreateCommand();
            command.CommandText = sql;

            foreach (var parameter in parameters)
            {
                command.Parameters.Add(parameter);
            }

            return command;
        }
    }
}
