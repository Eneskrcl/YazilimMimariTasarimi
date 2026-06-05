using SmartCampusNotificationSystem.Domain.Models;
using System;

namespace SmartCampusNotificationSystem.Application.Factories
{
    // Factory Pattern: Duyuru nesnelerini dinamik ve merkezi üretir.
    public static class AnnouncementFactory
    {
        public static Announcement CreateAnnouncement(string type, string title, string content)
        {
            switch (type.ToLower())
            {
                case "exam":
                    return new ExamAnnouncement(title, content);
                case "event":
                    return new EventAnnouncement(title, content);
                default:
                    throw new ArgumentException("Geçersiz duyuru tipi!");
            }
        }
    }
}