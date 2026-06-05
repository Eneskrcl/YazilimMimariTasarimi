using System;
using SmartCampusNotificationSystem.Infrastructure.Logging;
using SmartCampusNotificationSystem.Domain.Entities;
using SmartCampusNotificationSystem.Application.Services;
using SmartCampusNotificationSystem.Application.Factories;
using SmartCampusNotificationSystem.Domain.Models;

namespace SmartCampusNotificationSystem.Presentation
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 0. Singleton Logger ile sistemi başlatalım
            Logger.Instance.Log("Akıllı Kampüs Duyuru Sistemi Başlatılıyor...");

            // Adım 1: Sisteme birkaç kullanıcı eklenir. (Öğretmen ve Öğrenciler)
            User student1 = new Student(1, "Enes Karaçil", "Email"); // Tercih: E-posta
            User student2 = new Student(2, "Ahmet Yılmaz", "SMS");    // Tercih: SMS
            User teacher1 = new Teacher(3, "Dr. Özgür Kul", "Push");  // Tercih: Mobil Bildirim

            Logger.Instance.Log("Kullanıcılar başarıyla belleğe eklendi.");

            // Adım 2: Kullanıcıların bildirim tercihleri belirlendi (Constructor içinde atandı).
            // Şimdi bu kullanıcıları Observer listesine (Yayıncıya) kayıt edelim.
            AnnouncementPublisher publisher = new AnnouncementPublisher();
            publisher.RegisterObserver(student1);
            publisher.RegisterObserver(student2);
            publisher.RegisterObserver(teacher1);

            Logger.Instance.Log("Kullanıcılar duyuru yayıncısına (Subject) subscribe edildi.");

            // Adım 3 & 4: Yönetici yeni bir sınav duyurusu oluşturur. Factory uygun nesneyi üretir.
            Logger.Instance.Log("Yönetici panelinden yeni sınav duyurusu tetiklendi.");
            Announcement examAnn = AnnouncementFactory.CreateAnnouncement(
                "exam",
                "BİL 3204 Yazılım Mimari Finalleri",
                "Final sınavı 11 Haziran Perşembe günü saat 10:00'da yapılacaktır."
            );

            // Adım 5 & 6 & 7 & 8: Duyuru yayınlanır. Observer yapısı tetiklenir, Factory kanalları üretir ve konsola basılır.
            publisher.PublishAnnouncement(examAnn);

            Console.WriteLine("\n--------------------------------------------------\n");

            // İkinci bir senaryo: Bir etkinlik duyurusu yayınlayalım
            Logger.Instance.Log("Yönetici panelinden yeni etkinlik duyurusu tetiklendi.");
            Announcement eventAnn = AnnouncementFactory.CreateAnnouncement(
                "event",
                "Sektörle Buluşma Semineri",
                "Cuma günü saat 14:00'te konferans salonunda yapay zeka paneli olacaktır."
            );

            publisher.PublishAnnouncement(eventAnn);

            Logger.Instance.Log("Sistem kapatılıyor...");
            Console.ReadLine();
        }
    }
}