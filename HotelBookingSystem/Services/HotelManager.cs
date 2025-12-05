namespace HotelsManager
{
    public class HotelManager
    {
        private List<IRoom> _rooms = new List<IRoom>();
        private List<Booking> _bookings = new List<Booking>();
        private NotificationManager _notificationManager;

        public HotelManager(NotificationManager notificationManager)
        {
            _notificationManager = notificationManager;
        }

        public void AddRoom(IRoom room)
        {
            _rooms.Add(room);
        }

        public List<IRoom> GetAllRooms()
        {
            return _rooms.ToList();
        }

        public List<IRoom> FindAvailableRooms()
        {
            // TODO: Реализовать логику поиска доступных номеров
            return _rooms.Where(room => room.IsAvailable).ToList();
        }

        public List<IRoom> FindAvailableRooms(RoomType roomType)
        {
            // TODO: Реализовать поиск по типу номера
            return _rooms.Where(room => room.IsAvailable && room.Type == roomType).ToList();
        }

        public List<IRoom> FindAvailableRooms(DateTime checkIn, DateTime checkOut, RoomType? roomType = null, int? minCapacity = null)
        {
            var availableRooms = _rooms.Where(room => room.IsAvailable).ToList();

            if (roomType.HasValue)
            {
                availableRooms = availableRooms.Where(room => room.Type == roomType.Value).ToList();
            }

            if (minCapacity.HasValue)
            {
                availableRooms = availableRooms.Where(room => room.Capacity >= minCapacity.Value).ToList();
            }

            var conflictingBookings = _bookings
                .Where(b => !b.IsCancelled && b.IsConfirmed &&
                           ((b.CheckIn <= checkIn && b.CheckOut > checkIn) ||
                            (b.CheckIn < checkOut && b.CheckOut >= checkOut) ||
                            (b.CheckIn >= checkIn && b.CheckOut <= checkOut)))
                .Select(b => b.Room.RoomNumber)
                .ToList();

            return availableRooms.Where(room => !conflictingBookings.Contains(room.RoomNumber)).ToList();
        }

        // TODO: Реализовать методы бронирования
        public Booking CreateBooking(string roomNumber, string guestName, string guestEmail, 
                                   DateTime checkIn, DateTime checkOut, IPriceStrategy priceStrategy)
        {
            if (checkIn >= checkOut)
            {
                throw new ArgumentException("Дата заезда должна быть раньше даты выезда");
            }

            var room = _rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
            if (room == null)
            {
                throw new ArgumentException($"Номер {roomNumber} не найден");
            }

            if (!room.IsAvailable)
            {
                throw new InvalidOperationException($"Номер {roomNumber} недоступен");
            }

            var conflictingBooking = _bookings
                .FirstOrDefault(b => !b.IsCancelled && b.IsConfirmed && 
                                    b.Room.RoomNumber == roomNumber &&
                                    ((b.CheckIn <= checkIn && b.CheckOut > checkIn) ||
                                     (b.CheckIn < checkOut && b.CheckOut >= checkOut) ||
                                     (b.CheckIn >= checkIn && b.CheckOut <= checkOut)));

            if (conflictingBooking != null)
            {
                throw new InvalidOperationException($"Номер {roomNumber} уже забронирован на указанные даты");
            }

            var booking = new Booking(room, guestName, checkIn, checkOut, priceStrategy, _notificationManager);
            booking.SetGuestEmail(guestEmail);
            _bookings.Add(booking);

            return booking;
        }

        // TODO: Реализовать методы статистики
        public void ShowHotelStatus()
        {
            Console.WriteLine("\n=== СТАТУС ОТЕЛЯ ===");
            Console.WriteLine($"Всего номеров: {_rooms.Count}");
            Console.WriteLine($"Доступных номеров: {_rooms.Count(r => r.IsAvailable)}");
            Console.WriteLine($"Занятых номеров: {_rooms.Count(r => !r.IsAvailable)}");
            Console.WriteLine($"Всего бронирований: {_bookings.Count}");
            Console.WriteLine($"Подтвержденных бронирований: {_bookings.Count(b => b.IsConfirmed && !b.IsCancelled)}");
            Console.WriteLine($"Отмененных бронирований: {_bookings.Count(b => b.IsCancelled)}");
        }

        public Dictionary<RoomType, int> GetRoomStatistics()
        {
            return _rooms
                .GroupBy(room => room.Type)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public List<Booking> GetBookings()
        {
            return _bookings.ToList();
        }

        public Booking GetBooking(string bookingId)
        {
            return _bookings.FirstOrDefault(b => b.BookingId == bookingId);
        }
    }
}
