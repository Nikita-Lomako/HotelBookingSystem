namespace HotelsManager
{
    public interface INotification
    {
        bool Send(string message, string recipient);
        NotificationType Type { get; }
    }
}
