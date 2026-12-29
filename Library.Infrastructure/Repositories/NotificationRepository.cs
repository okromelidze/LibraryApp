using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly string _path = "C:\\Users\\VENTURY\\source\\repos\\LibraryApp\\Library.Infrastructure\\Data\\notifications.txt";

        public List<Notification> GetAll()
        {
            List<Notification> notifications = new();

            if (!File.Exists(_path))
                return notifications;

            foreach (var line in File.ReadAllLines(_path))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split('|');

                if (parts.Length != 6)
                    continue;

                notifications.Add(new Notification
                {
                    Id = int.Parse(parts[0]),
                    UserId = int.Parse(parts[1]),
                    BorrowRecordId = Guid.Parse(parts[2]),
                    Message = parts[3],
                    SentDate = DateTime.Parse(parts[4]),
                    IsSent = bool.Parse(parts[5])
                });
            }

            return notifications;
        }

        public void Add(Notification notification)
        {
            var notifications = GetAll();

            notification.Id = notifications.Count == 0
                ? 1
                : notifications.Max(x => x.Id) + 1;

            Directory.CreateDirectory("Data");

            File.AppendAllLines(_path, new[]
            {
                $"{notification.Id}|{notification.UserId}|" +
                $"{notification.BorrowRecordId}|{notification.Message}|" +
                $"{notification.SentDate:O}|{notification.IsSent}"
            });
        }
    }
}
