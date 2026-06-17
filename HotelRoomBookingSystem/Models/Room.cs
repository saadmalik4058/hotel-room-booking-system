namespace HotelRoomBookingSystem.Models
{
    /// <summary>
    /// Represents a single hotel room. Maps to the "Rooms" table.
    /// </summary>
    public class Room
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; }      // e.g. Single, Double, Suite
        public decimal PricePerNight { get; set; }
        public int Capacity { get; set; }
        public string Status { get; set; }         // Available, Maintenance

        // Shown in dropdowns / grids.
        public override string ToString()
        {
            return RoomNumber + " (" + RoomType + ")";
        }
    }
}
