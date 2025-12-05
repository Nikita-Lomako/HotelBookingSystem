namespace HotelsManager
{
    public class Booking
    {
        private List<INotification> _notifications = new List<INotification>();
        private NotificationManager? _notificationManager;

        public string BookingId { get; private set; }
        public IRoom Room { get; private set; }
        public string GuestName { get; private set; }
        public string? GuestEmail { get; private set; }
        public DateTime CheckIn { get; private set; }
        public DateTime CheckOut { get; private set; }
        public decimal TotalPrice { get; private set; }
        public bool IsConfirmed { get; private set; }
        public bool IsCancelled { get; private set; }

        // TODO: Реализовать конструктор
        public Booking(IRoom room, string guestName, DateTime checkIn, DateTime checkOut, IPriceStrategy priceStrategy, NotificationManager? notificationManager = null)
        {
            BookingId = Guid.NewGuid().ToString();
            Room = room;
            GuestName = guestName;
            CheckIn = checkIn;
            CheckOut = checkOut;
            _notificationManager = notificationManager;

            int days = (checkOut - checkIn).Days;
            TotalPrice = priceStrategy.CalculatePrice(room.BasePrice, days, checkIn);
        }

        public void SetGuestEmail(string email)
        {
            GuestEmail = email;
        }

        public void AddNotification(INotification notification)
        {
            _notifications.Add(notification);
        }

        // TODO: Реализовать методы подтверждения и отмены брони
        public void Confirm()
        {
            if (IsCancelled)
            {
                throw new InvalidOperationException("Нельзя подтвердить отмененное бронирование");
            }

            if (IsConfirmed)
            {
                throw new InvalidOperationException("Бронирование уже подтверждено");
            }

            IsConfirmed = true;
            Room.IsAvailable = false;
            Notify($"Ваше бронирование #{BookingId} подтверждено. Номер: {Room.GetDescription()}, Стоимость: {TotalPrice} руб.");
        }

        public void Cancel()
        {
            if (IsCancelled)
            {
                throw new InvalidOperationException("Бронирование уже отменено");
            }

            IsCancelled = true;
            if (IsConfirmed)
            {
                Room.IsAvailable = true;
            }
            Notify($"Ваше бронирование #{BookingId} отменено.");
        }

        // TODO: Реализовать систему уведомлений (Observer pattern)
        private void Notify(string message)
        {
            if (_notificationManager != null)
            {
                _notificationManager.Broadcast(message, GuestEmail ?? GuestName);
            }
            else
            {
                foreach (var notification in _notifications)
                {
                    notification.Send(message, GuestEmail ?? GuestName);
                }
            }
        }
    }
}
