namespace HotelsManager
{
    public class PushNotification : INotification
    {
        public NotificationType Type => NotificationType.Push;

        public bool Send(string message, string recipient)
        {
            // В реальном приложении здесь была бы интеграция с push-уведомлениями
            Console.WriteLine($"🔔 Push-уведомление для {recipient}: {message}");
            return true;
        }
    }
}

