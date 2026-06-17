using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using HotelRoomBookingSystem.Models;

namespace HotelRoomBookingSystem.Data
{
    /// <summary>Data Access Layer for Guests (Criterion 3: ADO.NET).</summary>
    public class GuestRepository
    {
        public List<Guest> GetAll()
        {
            var guests = new List<Guest>();
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, FullName, Phone, Email, IdNumber FROM Guests ORDER BY FullName;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        guests.Add(MapGuest(reader));
                }
            }
            return guests;
        }

        public Guest GetById(int id)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, FullName, Phone, Email, IdNumber FROM Guests WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapGuest(reader);
                }
            }
            return null;
        }

        public int Insert(Guest guest)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO Guests (FullName, Phone, Email, IdNumber) " +
                    "VALUES ($name, $phone, $email, $idnum); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$name", guest.FullName);
                cmd.Parameters.AddWithValue("$phone", (object)guest.Phone ?? "");
                cmd.Parameters.AddWithValue("$email", (object)guest.Email ?? "");
                cmd.Parameters.AddWithValue("$idnum", (object)guest.IdNumber ?? "");
                return (int)(long)cmd.ExecuteScalar();
            }
        }

        public void Update(Guest guest)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "UPDATE Guests SET FullName = $name, Phone = $phone, Email = $email, " +
                    "IdNumber = $idnum WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$name", guest.FullName);
                cmd.Parameters.AddWithValue("$phone", (object)guest.Phone ?? "");
                cmd.Parameters.AddWithValue("$email", (object)guest.Email ?? "");
                cmd.Parameters.AddWithValue("$idnum", (object)guest.IdNumber ?? "");
                cmd.Parameters.AddWithValue("$id", guest.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Guests WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static Guest MapGuest(SqliteDataReader reader)
        {
            return new Guest
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Phone = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Email = reader.IsDBNull(3) ? "" : reader.GetString(3),
                IdNumber = reader.IsDBNull(4) ? "" : reader.GetString(4)
            };
        }
    }
}
