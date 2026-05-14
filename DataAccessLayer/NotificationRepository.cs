using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NotificationSystem.Models;

namespace NotificationSystem.DataAccessLayer
{
    public class NotificationRepository : RepositoryBase<Notification>
    {
        public override void Add(Notification n)
        {
            context.Notifications.Add(n);
            Console.WriteLine($"[Tracker] State before SaveChanges: {context.Entry(n).State}");
            context.SaveChanges();
            Console.WriteLine($"[Tracker] State after SaveChanges: {context.Entry(n).State}");
        }

        public override List<Notification> GetAll()
        {
            return [.. context.Notifications];
        }

        public override Notification? GetById(int id)
        {
            return context.Notifications.Find(id);
        }

        public override void Delete(int id)
        {
            var n = GetById(id);
            if (n != null)
            {
                context.Notifications.Remove(n);
                Console.WriteLine($"[Tracker] State after Remove: {context.Entry(n).State}");
                context.SaveChanges();
            }
        }

        public List<Notification> GetAllNotificationsWithUserNames()
        {
            var query = from n in context.Notifications
                        join u in context.Users on n.UserId equals u.Id
                        select new Notification
                        {
                            Id = n.Id,
                            UserId = n.UserId,
                            Message = n.Message,
                            SentDate = n.SentDate,
                            Channel = n.Channel,
                            UserName = u.Name
                        };
            return [.. query];
        }

        public void SaveNotification(Notification notification) => Add(notification);
        public List<Notification> GetAllNotifications() => GetAll();

        public List<Notification> GetNotificationsByUserId(int userId)
        {
            return [.. context.Notifications.Where(n => n.UserId == userId)];
        }
    }
}

