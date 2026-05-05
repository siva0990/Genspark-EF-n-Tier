using System;
using System.Collections.Generic;

namespace NotificationSystem.Models
{
    public partial class User : EntityBase
    {
        public override int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public List<Notification> NotificationHistory { get; set; } = new List<Notification>();

        public User(string name, string email, string phoneNumber)
        {
            Id = new Random().Next(1, 10000);
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
        }
    }
}
