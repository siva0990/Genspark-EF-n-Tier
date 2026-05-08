using System;
using NotificationSystem.Interfaces;
using NotificationSystem.Models;

namespace NotificationSystem.NotificationSenders
{
    public class SmsNotificationSender : INotificationSender
    {
        public void Send(User user, Notification notification)
        {
            Console.WriteLine($"[SMS] Sending to {user.Name} ({user.PhoneNumber}): {notification.Message}");
        }
    }
}
