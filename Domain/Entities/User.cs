using SmartCampusNotificationSystem.Domain.Observers;
using SmartCampusNotificationSystem.Domain.Models;
using System;

namespace SmartCampusNotificationSystem.Domain.Entities
{
    public abstract class User : INotificationObserver
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NotificationPreference { get; set; } // "Email", "SMS", "Push"

        protected User(int id, string name, string preference)
        {
            Id = id;
            Name = name;
            NotificationPreference = preference;
        }

        // Observer Pattern: Yeni duyuru geldiğinde tetiklenecek metot.
        // Altyapı katmanındaki somut servis çağrıları Presentation/Application katmanında bağlanacak.
        public abstract void Update(Announcement announcement);
    }
}