using System;

namespace NotificationSystem.Models
{
    public class Notification(int userId, string message, string channel = "Unknown") : EntityBase
    {
        public override int Id { get; set; }
        public int UserId { get; set; } = userId;
        public string Message { get; set; } = message;
        public DateTime SentDate { get; set; } = DateTime.Now;
        public string Channel { get; set; } = channel;
        public string? UserName { get; set; } 
    }
}

