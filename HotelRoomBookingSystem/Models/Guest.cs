namespace HotelRoomBookingSystem.Models
{
    /// <summary>
    /// Represents a hotel guest. Maps to the "Guests" table.
    /// </summary>
    public class Guest
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string IdNumber { get; set; }   // National ID / CNIC / passport

        public override string ToString()
        {
            return FullName;
        }
    }
}
