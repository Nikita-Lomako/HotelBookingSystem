namespace HotelsManager
{
    public class SMSNotification : INotification
    {
        public NotificationType Type => NotificationType.SMS;

        public bool Send(string message, string recipient)
        {
            // TODO: Реализовать логику отправки SMS
            // В реальном приложении здесь была бы интеграция с SMS-сервисом
            Console.WriteLine($"📱 SMS для {recipient}: {message}");
            return true;
        }
    }
}
