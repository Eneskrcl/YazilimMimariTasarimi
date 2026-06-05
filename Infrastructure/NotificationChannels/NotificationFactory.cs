using System;

namespace SmartCampusNotificationSystem.Infrastructure.NotificationChannels
{
    // Factory Pattern: Bildirim kanallarını üreten fabrika.
    public static class NotificationFactory
    {
        public static INotificationChannel CreateNotificationChannel(string preference)
        {
            switch (preference.ToLower())
            {
                case "email":
                    return new EmailChannel();
                case "sms":
                    return new SmsChannel();
                case "push":
                    return new PushChannel();
                default:
                    throw new ArgumentException($"'{preference}' geçerli bir bildirim kanalı değil!");
            }
        }
    }
}