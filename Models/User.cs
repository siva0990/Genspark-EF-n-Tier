using System;
using System.Collections.Generic;

namespace NotificationSystem.Models
{
    public partial class User : EntityBase
    {
        public override int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public virtual ICollection<Notification> NotificationHistory { get; set; } = [];
    }
}
