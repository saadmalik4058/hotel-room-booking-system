using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.Data
{
    /// <summary>
    /// Data Access Layer for Rooms (Criterion 3: ADO.NET).
    /// Every query is parameterized to prevent SQL injection, and every
    /// connection/command/reader is wrapped in a using block so it is disposed.
    /// </summary>
    public class RoomRepository
    {
        public List<Room> GetAll()
        {
            var rooms = new List<Room>();
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, RoomNumber, RoomType, PricePerNight, Capacity, Status " +
                                  "FROM Rooms ORDER BY RoomNumber;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        rooms.Add(MapRoom(reader));
                }
            }
            return rooms;
        }

        public Room GetById(int id)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, RoomNumber, RoomType, PricePerNight, Capacity, Status " +
                                  "FROM Rooms WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapRoom(reader);
                }
            }
            return null;
        }

        public int Insert(Room room)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO Rooms (RoomNumber, RoomType, PricePerNight, Capacity, Status) " +
                    "VALUES ($num, $type, $price, $cap, $status); " +
                    "SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$num", room.RoomNumber);
                cmd.Parameters.AddWithValue("$type", room.RoomType);
                cmd.Parameters.AddWithValue("$price", (double)room.PricePerNight);
                cmd.Parameters.AddWithValue("$cap", room.Capacity);
                cmd.Parameters.AddWithValue("$status", room.Status);
                long newId = (long)cmd.ExecuteScalar();
                return (int)newId;
            }
        }

        public void Update(Room room)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "UPDATE Rooms SET RoomNumber = $num, RoomType = $type, PricePerNight = $price, " +
                    "Capacity = $cap, Status = $status WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$num", room.RoomNumber);
                cmd.Parameters.AddWithValue("$type", room.RoomType);
                cmd.Parameters.AddWithValue("$price", (double)room.PricePerNight);
                cmd.Parameters.AddWithValue("$cap", room.Capacity);
                cmd.Parameters.AddWithValue("$status", room.Status);
                cmd.Parameters.AddWithValue("$id", room.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Rooms WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", id);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>True if the room number is already used by a different room.</summary>
        public bool RoomNumberExists(string roomNumber, int excludeId)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Rooms WHERE RoomNumber = $num AND Id <> $id;";
                cmd.Parameters.AddWithValue("$num", roomNumber);
                cmd.Parameters.AddWithValue("$id", excludeId);
                return (long)cmd.ExecuteScalar() > 0;
            }
        }

        // Translates a single data row into a Room object.
        private static Room MapRoom(SqliteDataReader reader)
        {
            return new Room
            {
                Id = reader.GetInt32(0),
                RoomNumber = reader.GetString(1),
                RoomType = reader.GetString(2),
                PricePerNight = (decimal)reader.GetDouble(3),
                Capacity = reader.GetInt32(4),
                Status = reader.GetString(5)
            };
        }
    }
}
