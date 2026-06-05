// ExamAnnouncement.cs
using System;

namespace SmartCampusNotificationSystem.Domain.Models
{
    public class ExamAnnouncement : Announcement
    {
        public ExamAnnouncement(string title, string content) : base(title, content) { }

        public override void DisplayDetails()
        {
            Console.WriteLine($"[Sınav Duyurusu] {Title} - {Content}");
        }
    }
}

