namespace HotelsManager
{
    public class EmailNotification : INotification
    {
        public NotificationType Type => NotificationType.Email;

        public bool Send(string message, string recipient)
        {
            // TODO: Реализовать логику отправки email
            // В реальном приложении здесь была бы интеграция с почтовым сервисом
            Console.WriteLine($"📧 Email для {recipient}: {message}");
            return true;
        }
    }
}
