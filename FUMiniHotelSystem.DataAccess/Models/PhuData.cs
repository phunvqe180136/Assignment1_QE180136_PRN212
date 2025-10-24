using System.Text.Json.Serialization;

namespace FUMiniHotelSystem.DataAccess.Models
{
    public class PhuData
    {
        [JsonPropertyName("customers")]
        public List<Customer> Customers { get; set; } = new List<Customer>();

        [JsonPropertyName("roomTypes")]
        public List<RoomType> RoomTypes { get; set; } = new List<RoomType>();

        [JsonPropertyName("rooms")]
        public List<Room> Rooms { get; set; } = new List<Room>();

        [JsonPropertyName("bookings")]
        public List<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
