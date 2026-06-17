using System.Collections.Generic;

namespace HotelRoomBookingSystem.Data
{
    /// <summary>
    /// Read-only aggregate queries used by the Dashboard charts.
    /// Kept separate so the dashboard does not depend on the CRUD repositories.
    /// </summary>
    public class StatsRepository
    {
        public int CountRooms()        { return ScalarCount("SELECT COUNT(*) FROM Rooms;"); }
        public int CountGuests()       { return ScalarCount("SELECT COUNT(*) FROM Guests;"); }
        public int CountBookings()     { return ScalarCount("SELECT COUNT(*) FROM Bookings;"); }
        public int CountAvailable()    { return ScalarCount("SELECT COUNT(*) FROM Rooms WHERE Status = 'Available';"); }

        public decimal TotalRevenue()
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT IFNULL(SUM(TotalAmount), 0) FROM Bookings WHERE Status <> 'Cancelled';";
                var result = cmd.ExecuteScalar();
                return (decimal)System.Convert.ToDouble(result);
            }
        }

        /// <summary>Number of bookings grouped by room type (for a bar chart).</summary>
        public Dictionary<string, double> BookingsByRoomType()
        {
            var data = new Dictionary<string, double>();
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT r.RoomType, COUNT(b.Id) FROM Rooms r " +
                    "LEFT JOIN Bookings b ON b.RoomId = r.Id " +
                    "GROUP BY r.RoomType ORDER BY r.RoomType;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        data[reader.GetString(0)] = reader.GetInt32(1);
                }
            }
            return data;
        }

        /// <summary>Revenue grouped by month (YYYY-MM) for a bar chart.</summary>
        public Dictionary<string, double> RevenueByMonth()
        {
            var data = new Dictionary<string, double>();
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT substr(CheckIn, 1, 7) AS Month, SUM(TotalAmount) FROM Bookings " +
                    "WHERE Status <> 'Cancelled' GROUP BY Month ORDER BY Month;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        data[reader.GetString(0)] = System.Convert.ToDouble(reader.GetValue(1));
                }
            }
            return data;
        }

        /// <summary>Room counts grouped by status (for a pie chart).</summary>
        public Dictionary<string, double> RoomsByStatus()
        {
            var data = new Dictionary<string, double>();
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT Status, COUNT(*) FROM Rooms GROUP BY Status;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        data[reader.GetString(0)] = reader.GetInt32(1);
                }
            }
            return data;
        }

        private int ScalarCount(string sql)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = sql;
                return (int)(long)cmd.ExecuteScalar();
            }
        }
    }
}
