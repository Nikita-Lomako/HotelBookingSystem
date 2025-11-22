namespace HotelsManager
{
    public class Booking
    {
        private List<INotification> _notifications = new List<INotification>();

        // TODO: Реализовать конструктор
        public Booking(IRoom room, string guestName, DateTime checkIn, DateTime checkOut, IPriceStrategy priceStrategy)
        {
            throw new NotImplementedException();
        }

        // TODO: Реализовать методы подтверждения и отмены брони
        public void Confirm()
        {
            throw new NotImplementedException();
        }

        public void Cancel()
        {
            throw new NotImplementedException();
        }

        // TODO: Реализовать систему уведомлений (Observer pattern)
        private void Notify(string message)
        {
            throw new NotImplementedException();
        }
    }
}
