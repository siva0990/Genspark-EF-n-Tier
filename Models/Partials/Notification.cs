using System;

namespace NotificationSystem.Models
{
    public partial class Notification
    {
        public Notification() { }

        public Notification(int userId, string message, string channel = "Unknown")
        {
            UserId = userId;
            Message = message;
            Channel = channel;
            SentDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{SentDate}] {Channel}: {Message}";
        }
    }
}
