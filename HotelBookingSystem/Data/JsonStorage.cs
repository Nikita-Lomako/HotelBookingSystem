using System.Text.Json;
using HotelsManager;

namespace HotelBookingSystem.Data
{
    public class JsonStorage
    {
        private readonly string _dataDirectory;
        private readonly string _roomsFile;
        private readonly string _bookingsFile;

        public JsonStorage(string dataDirectory = "Data")
        {
            _dataDirectory = dataDirectory;
            _roomsFile = Path.Combine(_dataDirectory, "rooms.json");
            _bookingsFile = Path.Combine(_dataDirectory, "bookings.json");

            if (!Directory.Exists(_dataDirectory))
            {
                Directory.CreateDirectory(_dataDirectory);
            }
        }

        public void SaveRooms(List<IRoom> rooms)
        {
            var roomData = rooms.Select(r => new RoomData
            {
                RoomNumber = r.RoomNumber,
                Type = r.Type,
                BasePrice = r.BasePrice,
                Capacity = r.Capacity,
                IsAvailable = r.IsAvailable
            }).ToList();

            var json = JsonSerializer.Serialize(roomData, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            File.WriteAllText(_roomsFile, json);
        }

        public List<IRoom> LoadRooms(RoomFactory factory)
        {
            if (!File.Exists(_roomsFile))
            {
                return new List<IRoom>();
            }

            var json = File.ReadAllText(_roomsFile);
            var roomData = JsonSerializer.Deserialize<List<RoomData>>(json);

            if (roomData == null)
            {
                return new List<IRoom>();
            }

            var rooms = new List<IRoom>();
            foreach (var data in roomData)
            {
                var room = factory.CreateRoom(data.Type, data.RoomNumber);
                room.IsAvailable = data.IsAvailable;
                rooms.Add(room);
            }

            return rooms;
        }

        public void SaveBookings(List<Booking> bookings)
        {
            var bookingData = bookings.Select(b => new BookingData
            {
                BookingId = b.BookingId,
                RoomNumber = b.Room.RoomNumber,
                RoomType = b.Room.Type,
                GuestName = b.GuestName,
                GuestEmail = b.GuestEmail,
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                TotalPrice = b.TotalPrice,
                IsConfirmed = b.IsConfirmed,
                IsCancelled = b.IsCancelled
            }).ToList();

            var json = JsonSerializer.Serialize(bookingData, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            File.WriteAllText(_bookingsFile, json);
        }

        public List<BookingData> LoadBookings()
        {
            if (!File.Exists(_bookingsFile))
            {
                return new List<BookingData>();
            }

            var json = File.ReadAllText(_bookingsFile);
            var bookingData = JsonSerializer.Deserialize<List<BookingData>>(json);

            return bookingData ?? new List<BookingData>();
        }

        private class RoomData
        {
            public string RoomNumber { get; set; } = string.Empty;
            public RoomType Type { get; set; }
            public decimal BasePrice { get; set; }
            public int Capacity { get; set; }
            public bool IsAvailable { get; set; }
        }

        public class BookingData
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
    }
}

