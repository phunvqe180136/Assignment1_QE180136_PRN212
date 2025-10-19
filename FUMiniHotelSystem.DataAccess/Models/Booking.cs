using System;

namespace FUMiniHotelSystem.DataAccess.Models
{
    public class Booking
    {
        public int BookingID { get; set; }
        public int CustomerID { get; set; }
        public int RoomID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string BookingStatus { get; set; } = "Pending"; // Pending, Confirmed, Cancelled, Completed
        public DateTime BookingDate { get; set; }
        public Customer? Customer { get; set; }
        public Room? Room { get; set; }
    }
}
