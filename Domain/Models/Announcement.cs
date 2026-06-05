using System;

namespace SmartCampusNotificationSystem.Domain.Models
{
    public abstract class Announcement
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime TargetDate { get; set; }

        protected Announcement(string title, string content)
        {
            Title = title;
            Content = content;
            TargetDate = DateTime.Now;
        }

        public abstract void DisplayDetails();
    }
}