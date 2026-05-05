using System;

namespace NotificationSystem.Models
{
    public partial class User
    {
        public override void DisplayInfo()
        {
            Console.WriteLine($"[User {Id}] {Name} | {Email} | {PhoneNumber}");
        }
        
        public override string ToString()
        {
            return $"{Name} ({Email})";
        }
    }
}
