using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace NotificationSystem.Models
{
    public partial class Notification : EntityBase
    {
        public override int Id { get; set; }
        public int UserId { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime SentDate { get; set; } = DateTime.Now;
        public string Channel { get; set; } = "Unknown";

        [NotMapped]
        public string? UserName { get; set; }
    }
}

