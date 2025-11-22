namespace HotelsManager
{
    public class HotelManager
    {
        private List<IRoom> _rooms = new List<IRoom>();
        private NotificationManager _notificationManager;

        public HotelManager(NotificationManager notificationManager)
        {
            _notificationManager = notificationManager;
        }

        public void AddRoom(IRoom room)
        {
            _rooms.Add(room);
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

        // TODO: Реализовать методы бронирования
        /*
        public Booking CreateBooking(string roomNumber, string guestName, string guestEmail, 
                                   DateTime checkIn, DateTime checkOut, IPriceStrategy priceStrategy)
        {
            throw new NotImplementedException();
        }
        */

        // TODO: Реализовать методы статистики
        public void ShowHotelStatus()
        {
            throw new NotImplementedException();
        }

        public Dictionary<RoomType, int> GetRoomStatistics()
        {
            throw new NotImplementedException();
        }
    }
}
