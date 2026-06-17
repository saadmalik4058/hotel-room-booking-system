using System;
using System.Configuration;
using Microsoft.Data.Sqlite;

namespace HotelRoomBookingSystem.Data
{
    /// <summary>
    /// Owns the single connection string and is responsible for opening connections
    /// and making sure the database/schema exists (Criterion 2: Database &amp; Connection).
    /// Every repository asks this class for a connection, so the connection logic
    /// lives in exactly one place.
    /// </summary>
    public static class DatabaseHelper
    {
        // Read once from App.config. If the config entry is missing for any reason,
        // fall back to a local file so the app still runs.
        private static readonly string ConnectionString = LoadConnectionString();

        private static string LoadConnectionString()
        {
            try
            {
                var setting = ConfigurationManager.ConnectionStrings["HotelDb"];
                if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                    return setting.ConnectionString;
            }
            catch
            {
                // Ignore and use the fallback below.
            }
            return "Data Source=hotel.db";
        }

        /// <summary>The connection string, exposed for callers that build their own connection (e.g. async).</summary>
        public static string ConnectionStringValue
        {
            get { return ConnectionString; }
        }

        /// <summary>Creates and opens a new connection. Callers wrap this in a using block.</summary>
        public static SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            // Enforce foreign keys (off by default in SQLite).
            using (var pragma = connection.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }
            return connection;
        }

        /// <summary>
        /// Creates the tables if they do not exist and seeds sample data the first time.
        /// Called once at application startup (see Program.cs).
        /// </summary>
        public static void Initialize()
        {
            using (var connection = GetConnection())
            {
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Rooms (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    RoomNumber    TEXT    NOT NULL UNIQUE,
    RoomType      TEXT    NOT NULL,
    PricePerNight REAL    NOT NULL,
    Capacity      INTEGER NOT NULL,
    Status        TEXT    NOT NULL
);

CREATE TABLE IF NOT EXISTS Guests (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName  TEXT NOT NULL,
    Phone     TEXT,
    Email     TEXT,
    IdNumber  TEXT
);

CREATE TABLE IF NOT EXISTS Bookings (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    RoomId      INTEGER NOT NULL,
    GuestId     INTEGER NOT NULL,
    CheckIn     TEXT    NOT NULL,
    CheckOut    TEXT    NOT NULL,
    TotalAmount REAL    NOT NULL,
    Status      TEXT    NOT NULL,
    CreatedAt   TEXT    NOT NULL,
    FOREIGN KEY (RoomId)  REFERENCES Rooms(Id),
    FOREIGN KEY (GuestId) REFERENCES Guests(Id)
);";
                    cmd.ExecuteNonQuery();
                }

                SeedIfEmpty(connection);
            }
        }

        private static void SeedIfEmpty(SqliteConnection connection)
        {
            // Only seed when the Rooms table is empty (i.e. very first run).
            long roomCount;
            using (var countCmd = connection.CreateCommand())
            {
                countCmd.CommandText = "SELECT COUNT(*) FROM Rooms;";
                roomCount = (long)countCmd.ExecuteScalar();
            }
            if (roomCount > 0) return;

            using (var transaction = connection.BeginTransaction())
            {
                // --- Rooms ---
                string[,] rooms =
                {
                    { "101", "Single", "5000",  "1", "Available" },
                    { "102", "Single", "5000",  "1", "Available" },
                    { "201", "Double", "8500",  "2", "Available" },
                    { "202", "Double", "8500",  "2", "Maintenance" },
                    { "301", "Suite",  "15000", "4", "Available" },
                    { "302", "Suite",  "15000", "4", "Available" }
                };
                for (int i = 0; i < rooms.GetLength(0); i++)
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText =
                            "INSERT INTO Rooms (RoomNumber, RoomType, PricePerNight, Capacity, Status) " +
                            "VALUES ($num, $type, $price, $cap, $status);";
                        cmd.Parameters.AddWithValue("$num", rooms[i, 0]);
                        cmd.Parameters.AddWithValue("$type", rooms[i, 1]);
                        cmd.Parameters.AddWithValue("$price", double.Parse(rooms[i, 2]));
                        cmd.Parameters.AddWithValue("$cap", int.Parse(rooms[i, 3]));
                        cmd.Parameters.AddWithValue("$status", rooms[i, 4]);
                        cmd.ExecuteNonQuery();
                    }
                }

                // --- Guests ---
                string[,] guests =
                {
                    { "Ayesha Khan",  "0300-1234567", "ayesha@example.com",  "42101-1234567-8" },
                    { "Bilal Ahmed",  "0321-7654321", "bilal@example.com",   "42201-7654321-1" },
                    { "Sara Malik",   "0333-1112233", "sara@example.com",    "42301-1112233-4" }
                };
                for (int i = 0; i < guests.GetLength(0); i++)
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText =
                            "INSERT INTO Guests (FullName, Phone, Email, IdNumber) " +
                            "VALUES ($name, $phone, $email, $id);";
                        cmd.Parameters.AddWithValue("$name", guests[i, 0]);
                        cmd.Parameters.AddWithValue("$phone", guests[i, 1]);
                        cmd.Parameters.AddWithValue("$email", guests[i, 2]);
                        cmd.Parameters.AddWithValue("$id", guests[i, 3]);
                        cmd.ExecuteNonQuery();
                    }
                }

                // --- A few sample bookings (spread across months for the charts) ---
                AddSeedBooking(connection, transaction, 1, 1, "2026-01-05", "2026-01-08", 15000, "CheckedOut");
                AddSeedBooking(connection, transaction, 3, 2, "2026-02-10", "2026-02-13", 25500, "CheckedOut");
                AddSeedBooking(connection, transaction, 5, 3, "2026-03-01", "2026-03-04", 45000, "Confirmed");
                AddSeedBooking(connection, transaction, 1, 2, "2026-03-15", "2026-03-17", 10000, "Confirmed");

                transaction.Commit();
            }
        }

        private static void AddSeedBooking(SqliteConnection connection, SqliteTransaction transaction,
            int roomId, int guestId, string checkIn, string checkOut, double total, string status)
        {
            using (var cmd = connection.CreateCommand())
            {
                cmd.Transaction = transaction;
                cmd.CommandText =
                    "INSERT INTO Bookings (RoomId, GuestId, CheckIn, CheckOut, TotalAmount, Status, CreatedAt) " +
                    "VALUES ($room, $guest, $in, $out, $total, $status, $created);";
                cmd.Parameters.AddWithValue("$room", roomId);
                cmd.Parameters.AddWithValue("$guest", guestId);
                cmd.Parameters.AddWithValue("$in", checkIn);
                cmd.Parameters.AddWithValue("$out", checkOut);
                cmd.Parameters.AddWithValue("$total", total);
                cmd.Parameters.AddWithValue("$status", status);
                cmd.Parameters.AddWithValue("$created", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
        }
    }
}
