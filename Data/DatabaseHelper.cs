using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using CMPG212App.Models;
using System.Data;

namespace CMPG212App.Data
{
    public static class DatabaseHelper
    {
        private static string dbPath = Path.Combine(FileSystem.AppDataDirectory, "appdata.db");

        public static void InitializeDatabase()
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Email TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Marks (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    Subject TEXT NOT NULL,
                    Mark INTEGER NOT NULL,
                    Date TEXT NOT NULL,
                    FOREIGN KEY(UserId) REFERENCES Users(Id)
                );
            ";
                    command.ExecuteNonQuery();
        }

        // just added
        private static int GetUserIdByEmail(string email)
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id FROM Users WHERE Email = $email";
            command.Parameters.AddWithValue("$email", email);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return reader.GetInt32(0);
            }

            return -1; // Not found
        }

        //just added
        public static bool AddMark(string userEmail, string subject, int mark, string date)
        {
            int userId = GetUserIdByEmail(userEmail);
            if (userId == -1)
                return false;

            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
            INSERT INTO Marks (UserId, Subject, Mark, Date)
            VALUES ($userId, $subject, $mark, $date)";
                command.Parameters.AddWithValue("$userId", userId);
                command.Parameters.AddWithValue("$subject", subject);
                command.Parameters.AddWithValue("$mark", mark);
                command.Parameters.AddWithValue("$date", date);

                command.ExecuteNonQuery();
                return true;
        }


        public static bool RegisterUser(User user)
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Users (Name, Email, Password) VALUES ($name, $email, $password)";
            command.Parameters.AddWithValue("$name", user.Name);
            command.Parameters.AddWithValue("$email", user.Email);
            command.Parameters.AddWithValue("$password", user.Password); // Add password hashing for real projects

            try
            {
                command.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool ValidateUser(string email, string password)
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Users WHERE Email = $email AND Password = $password";
            command.Parameters.AddWithValue("$email", email);
            command.Parameters.AddWithValue("$password", password);

            var count = Convert.ToInt32(command.ExecuteScalar());
            return count > 0;
        }

        public static bool ResetPassword(string email, string newPassword)
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "UPDATE Users SET Password = $newPassword WHERE Email = $email";
            command.Parameters.AddWithValue("$newPassword", newPassword);
            command.Parameters.AddWithValue("$email", email);

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        // just added
        public static List<(int Id, string Subject, int Mark, string Date)> GetUserMarks(string userEmail)

        {
            int userId = GetUserIdByEmail(userEmail);
            var marks = new List<(int, string, int, string)>();

            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"SELECT Id, Subject, Mark, Date FROM Marks WHERE UserId = $userId ORDER BY Date DESC";
            command.Parameters.AddWithValue("$userId", userId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string subject = reader.GetString(1);
                int mark = reader.GetInt32(2);
                string date = reader.GetString(3);
                marks.Add((id, subject, mark, date));
            }

            return marks;
        }

        //just addedz 
        public static bool UpdateMark(int markId, string subject, int mark, string date)
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
        UPDATE Marks
        SET Subject = $subject, Mark = $mark, Date = $date
        WHERE Id = $id";
            command.Parameters.AddWithValue("$subject", subject);
            command.Parameters.AddWithValue("$mark", mark);
            command.Parameters.AddWithValue("$date", date);
            command.Parameters.AddWithValue("$id", markId);

            return command.ExecuteNonQuery() > 0;
        }

        //just added
        public static bool DeleteMark(int markId)
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Marks WHERE Id = $id";
            command.Parameters.AddWithValue("$id", markId);

            return command.ExecuteNonQuery() > 0;
        }

        public static string GetNameByEmail(string email)
        {
            using var connecton = new SqliteConnection($"Data Source = {dbPath}");
            connecton.Open();

            var command = connecton.CreateCommand();
            command.CommandText = "SELECT Name FROM Users WHERE Email = $email";
            command.Parameters.AddWithValue("$email", email);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return reader.GetString(0);
            }

            return "";
        }

    }
}
