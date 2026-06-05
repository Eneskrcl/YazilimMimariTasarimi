using System;
using SmartCampusNotificationSystem.Domain.Models;

namespace SmartCampusNotificationSystem.Domain.Entities
{
    public class Teacher : User
    {
        public Teacher(int id, string name, string preference) : base(id, name, preference) { }

        public override void Update(Announcement announcement)
        {
            Console.WriteLine($"🔔 [Öğretmen Observer] {Name} için güncelleme tetiklendi. Tercih: {NotificationPreference}");
        }
    }
}