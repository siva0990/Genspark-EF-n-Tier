using System;
using System.Collections.Generic;

namespace NotificationSystem.Models
{
    public partial class User(string name, string email, string phoneNumber) : EntityBase
    {
        public override int Id { get; set; }
        public string Name { get; set; } = name;
        public string Email { get; set; } = email;
        public string PhoneNumber { get; set; } = phoneNumber;
        public List<Notification> NotificationHistory { get; set; } = [];
    }
}
