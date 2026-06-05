using SmartCampusNotificationSystem.Domain.Models;

namespace SmartCampusNotificationSystem.Domain.Observers
{
    // Observer Pattern: Bildirim alacak her sınıf bu arayüzü uygulamalıdır.
    public interface INotificationObserver
    {
        string Name { get; }
        string NotificationPreference { get; } // "Email", "SMS", "Push"
        void Update(Announcement announcement);
    }
}