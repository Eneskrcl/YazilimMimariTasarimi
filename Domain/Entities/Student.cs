using System;
using SmartCampusNotificationSystem.Domain.Models;

namespace SmartCampusNotificationSystem.Domain.Entities
{
    public class Student : User
    {
        public Student(int id, string name, string preference) : base(id, name, preference) { }

        public override void Update(Announcement announcement)
        {
            // Tetiklenme mekanizması Presentation katmanında NotificationCenter üzerinden simüle edilecek
            Console.WriteLine($"🔔 [Öğrenci Observer] {Name} için güncelleme tetiklendi. Tercih: {NotificationPreference}");
        }
    }
}