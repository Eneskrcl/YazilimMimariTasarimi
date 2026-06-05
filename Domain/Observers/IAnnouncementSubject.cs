namespace SmartCampusNotificationSystem.Domain.Observers
{
    // Observer Pattern: Duyuru yayınlayan merkezin arayüzü.
    public interface IAnnouncementSubject
    {
        void RegisterObserver(INotificationObserver observer);
        void RemoveObserver(INotificationObserver observer);
        void NotifyObservers();
    }
}