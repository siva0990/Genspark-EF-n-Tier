using System;

namespace NotificationSystem.Models
{
    public class Notification
    {
        public string Message { get; set; }
        public DateTime SentDate { get; set; }
        public string Channel { get; set; }

        public Notification(string message, string channel = "Unknown")
        {
            Message = message;
            SentDate = DateTime.Now;
            Channel = channel;
        }
    }
}
