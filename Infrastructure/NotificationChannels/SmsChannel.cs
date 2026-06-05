using System;

namespace SmartCampusNotificationSystem.Infrastructure.NotificationChannels
{
    public class SmsChannel : INotificationChannel
    {
        public void Send(string message) => Console.WriteLine($"💬 [SMS Kanalı] Gönderildi -> {message}");
    }
}