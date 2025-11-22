namespace HotelsManager
{
    public class SMSNotification : INotification
    {
        public NotificationType Type => NotificationType.SMS;

        public bool Send(string message, string recipient)
        {
            // TODO: Реализовать логику отправки SMS
            Console.WriteLine($"📱 SMS для {recipient}: {message}");
            return true;
        }
    }
}
