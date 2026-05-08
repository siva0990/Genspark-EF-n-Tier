using System;
using System.Collections.Generic;
using System.Linq;
using NotificationSystem.Models;

namespace NotificationSystem.DataAccessLayer
{
    public class NotificationRepository : RepositoryBase<Notification>
    {
        public void SaveNotification(Notification notification) => Add(notification);
        public List<Notification> GetAllNotifications() => GetAll();

        public List<Notification> GetNotificationsByUserId(int userId)
        {
            return [.. GetAll().Where(n => n.UserId == userId)];
        }

    }
}

