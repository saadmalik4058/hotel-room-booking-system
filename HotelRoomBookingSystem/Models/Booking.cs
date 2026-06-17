using System;

namespace HotelRoomBookingSystem.Models
{
    /// <summary>
    /// Represents a reservation linking a Guest to a Room for a date range.
    /// Maps to the "Bookings" table.
    /// </summary>
    public class Booking
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public int GuestId { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }      // Confirmed, CheckedOut, Cancelled
        public DateTime CreatedAt { get; set; }

        /// <summary>Number of nights between check-in and check-out.</summary>
        public int Nights
        {
            get
            {
                int nights = (CheckOut.Date - CheckIn.Date).Days;
                return nights < 0 ? 0 : nights;
            }
        }
    }

    /// <summary>
    /// Read-only view used by the bookings grid. It carries the room number and
    /// guest name from a JOIN so the user sees friendly text instead of raw IDs.
    /// </summary>
    public class BookingView
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; }
        public string GuestName { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int Nights { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }
}
