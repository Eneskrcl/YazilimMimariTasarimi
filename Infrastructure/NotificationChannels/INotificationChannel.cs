namespace SmartCampusNotificationSystem.Infrastructure.NotificationChannels
{
    public interface INotificationChannel
    {
        void Send(string message);
    }
}