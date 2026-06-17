using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.Data
{
    /// <summary>Data Access Layer for Bookings (Criterion 3: ADO.NET).</summary>
    public class BookingRepository
    {
        private const string DateFormat = "yyyy-MM-dd";

        // SELECT used by the grid: joins Rooms and Guests so we show names, not IDs.
        private const string ViewSelect =
            "SELECT b.Id, r.RoomNumber, g.FullName, b.CheckIn, b.CheckOut, b.TotalAmount, b.Status " +
            "FROM Bookings b " +
            "JOIN Rooms r  ON r.Id = b.RoomId " +
            "JOIN Guests g ON g.Id = b.GuestId " +
            "ORDER BY b.CheckIn DESC;";

        public List<BookingView> GetAllView()
        {
            var list = new List<BookingView>();
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = ViewSelect;
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(MapView(reader));
                }
            }
            return list;
        }

        /// <summary>
        /// Asynchronous version used by the main list view (Bonus: async operation).
        /// It frees the UI thread while the database work happens.
        /// </summary>
        public async Task<List<BookingView>> GetAllViewAsync()
        {
            var list = new List<BookingView>();
            using (var connection = new SqliteConnection(DatabaseHelper.ConnectionStringValue))
            {
                await connection.OpenAsync();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = ViewSelect;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                            list.Add(MapView((SqliteDataReader)reader));
                    }
                }
            }
            return list;
        }

        public Booking GetById(int id)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT Id, RoomId, GuestId, CheckIn, CheckOut, TotalAmount, Status, CreatedAt " +
                    "FROM Bookings WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapBooking(reader);
                }
            }
            return null;
        }

        public int Insert(Booking booking)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO Bookings (RoomId, GuestId, CheckIn, CheckOut, TotalAmount, Status, CreatedAt) " +
                    "VALUES ($room, $guest, $in, $out, $total, $status, $created); SELECT last_insert_rowid();";
                AddBookingParams(cmd, booking);
                cmd.Parameters.AddWithValue("$created", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                return (int)(long)cmd.ExecuteScalar();
            }
        }

        public void Update(Booking booking)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "UPDATE Bookings SET RoomId = $room, GuestId = $guest, CheckIn = $in, CheckOut = $out, " +
                    "TotalAmount = $total, Status = $status WHERE Id = $id;";
                AddBookingParams(cmd, booking);
                cmd.Parameters.AddWithValue("$id", booking.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Bookings WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", id);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Returns true if the room already has a booking that overlaps the given dates.
        /// Used to stop double-booking the same room (Criterion 5: Validation).
        /// excludeBookingId lets us ignore the booking currently being edited.
        /// </summary>
        public bool HasOverlap(int roomId, DateTime checkIn, DateTime checkOut, int excludeBookingId)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                // Two ranges overlap when each starts before the other ends.
                cmd.CommandText =
                    "SELECT COUNT(*) FROM Bookings " +
                    "WHERE RoomId = $room AND Id <> $exclude AND Status <> 'Cancelled' " +
                    "AND CheckIn < $out AND CheckOut > $in;";
                cmd.Parameters.AddWithValue("$room", roomId);
                cmd.Parameters.AddWithValue("$exclude", excludeBookingId);
                cmd.Parameters.AddWithValue("$in", checkIn.ToString(DateFormat));
                cmd.Parameters.AddWithValue("$out", checkOut.ToString(DateFormat));
                return (long)cmd.ExecuteScalar() > 0;
            }
        }

        // ---- helpers ----

        private void AddBookingParams(SqliteCommand cmd, Booking b)
        {
            cmd.Parameters.AddWithValue("$room", b.RoomId);
            cmd.Parameters.AddWithValue("$guest", b.GuestId);
            cmd.Parameters.AddWithValue("$in", b.CheckIn.ToString(DateFormat));
            cmd.Parameters.AddWithValue("$out", b.CheckOut.ToString(DateFormat));
            cmd.Parameters.AddWithValue("$total", (double)b.TotalAmount);
            cmd.Parameters.AddWithValue("$status", b.Status);
        }

        private static Booking MapBooking(SqliteDataReader reader)
        {
            return new Booking
            {
                Id = reader.GetInt32(0),
                RoomId = reader.GetInt32(1),
                GuestId = reader.GetInt32(2),
                CheckIn = DateTime.Parse(reader.GetString(3)),
                CheckOut = DateTime.Parse(reader.GetString(4)),
                TotalAmount = (decimal)reader.GetDouble(5),
                Status = reader.GetString(6),
                CreatedAt = DateTime.Parse(reader.GetString(7))
            };
        }

        private static BookingView MapView(SqliteDataReader reader)
        {
            var checkIn = DateTime.Parse(reader.GetString(3));
            var checkOut = DateTime.Parse(reader.GetString(4));
            int nights = (checkOut.Date - checkIn.Date).Days;
            return new BookingView
            {
                Id = reader.GetInt32(0),
                RoomNumber = reader.GetString(1),
                GuestName = reader.GetString(2),
                CheckIn = checkIn,
                CheckOut = checkOut,
                Nights = nights < 0 ? 0 : nights,
                TotalAmount = (decimal)reader.GetDouble(5),
                Status = reader.GetString(6)
            };
        }
    }
}
