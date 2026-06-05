using SmartCampusNotificationSystem.Domain.Observers;
using SmartCampusNotificationSystem.Domain.Models;
using SmartCampusNotificationSystem.Infrastructure.NotificationChannels;
using System;

namespace SmartCampusNotificationSystem.Application.Services
{
    // Singleton Pattern: Sistemde sadece tek bir bildirim yönetim merkezi olmalıdır.
    public class NotificationCenter
    {
        private static NotificationCenter _instance;
        private static readonly object _lock = new object();

        // Constructor private yapılarak dışarıdan new'lenmesi engellenir.
        private NotificationCenter() { }

        public static NotificationCenter Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new NotificationCenter();
                    }
                    return _instance;
                }
            }
        }

        // Observer'dan gelen isteği doğru bildirim kanalına yönlendirir
        public void RouteNotification(INotificationObserver observer, Announcement announcement)
        {
            // Altyapı katmanındaki fabrikadan ilgili servisi alıp çalıştırıyoruz
            try
            {
                var channel = NotificationFactory.CreateNotificationChannel(observer.NotificationPreference);
                string fullMessage = $"Sayın {observer.Name}, {announcement.Title}: {announcement.Content}";
                channel.Send(fullMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata: {ex.Message}");
            }
        }
    }
}