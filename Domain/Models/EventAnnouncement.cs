using System;

namespace SmartCampusNotificationSystem.Domain.Models
{
    public class EventAnnouncement : Announcement
    {
        public EventAnnouncement(string title, string content) : base(title, content) { }

        public override void DisplayDetails()
        {
            Console.WriteLine($"[Seminer/Etkinlik Duyurusu] {Title} - {Content}");
        }
    }
}