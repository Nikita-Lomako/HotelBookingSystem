using HotelsManager;

namespace HotelBookingSystem.Api.DTOs
{
    public class RoomDto
    {
        public string RoomNumber { get; set; } = string.Empty;
        public RoomType Type { get; set; }
        public decimal BasePrice { get; set; }
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}

