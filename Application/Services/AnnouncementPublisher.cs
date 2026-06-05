using SmartCampusNotificationSystem.Domain.Observers;
using SmartCampusNotificationSystem.Domain.Models;
using System.Collections.Generic;
using System;

namespace SmartCampusNotificationSystem.Application.Services
{
    // Observer Pattern: Yayıncı (Subject) yapısı.
    public class AnnouncementPublisher : IAnnouncementSubject
    {
        private readonly List<INotificationObserver> _observers = new List<INotificationObserver>();
        private Announcement _currentAnnouncement;

        public void RegisterObserver(INotificationObserver observer)
        {
            if (!_observers.Contains(observer))
                _observers.Add(observer);
        }

        public void RemoveObserver(INotificationObserver observer)
        {
            if (_observers.Contains(observer))
                _observers.Remove(observer);
        }

        public void PublishAnnouncement(Announcement announcement)
        {
            _currentAnnouncement = announcement;
            Console.WriteLine($"\n📢 YENİ DUYURU YAYINLANDI: {announcement.Title}");
            NotifyObservers();
        }

        public void NotifyObservers()
        {
            foreach (var observer in _observers)
            {
                // Her aboneye yeni duyuruyu pasla
                observer.Update(_currentAnnouncement);

                // Dağıtımı koordine etmesi için NotificationCenter çağrılıyor (Simülasyon için)
                NotificationCenter.Instance.RouteNotification(observer, _currentAnnouncement);
            }
        }
    }
}