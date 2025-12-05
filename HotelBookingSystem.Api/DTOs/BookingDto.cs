using HotelsManager;

namespace HotelBookingSystem.Api.DTOs
{
    public class BookingDto
    {
        public string BookingId { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public RoomType RoomType { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public string? GuestEmail { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsConfirmed { get; set; }
        public bool IsCancelled { get; set; }
    }

    public class CreateBookingDto
    {
        public string RoomNumber { get; set; } = string.Empty;
        public string GuestName { get; set; } = string.Empty;
        public string GuestEmail { get; set; } = string.Empty;
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public string PriceStrategy { get; set; } = "Regular"; // Regular, Weekend, Seasonal
    }

    public class SearchRoomsDto
    {
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public RoomType? RoomType { get; set; }
        public int? MinCapacity { get; set; }
    }

    public class CreateRoomDto
    {
        public string RoomNumber { get; set; } = string.Empty;
        public RoomType Type { get; set; }
    }
}

