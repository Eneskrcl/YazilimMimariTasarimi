using System;

namespace SmartCampusNotificationSystem.Infrastructure.NotificationChannels
{
    public class PushChannel : INotificationChannel
    {
        public void Send(string message) => Console.WriteLine($"📱 [Mobil Push Kanalı] Gönderildi -> {message}");
    }
}