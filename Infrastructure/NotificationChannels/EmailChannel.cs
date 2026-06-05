
using System;

namespace SmartCampusNotificationSystem.Infrastructure.NotificationChannels
{
    public class EmailChannel : INotificationChannel
    {
        public void Send(string message) => Console.WriteLine($"📧 [E-Posta Kanalı] Gönderildi -> {message}");
    }
}

