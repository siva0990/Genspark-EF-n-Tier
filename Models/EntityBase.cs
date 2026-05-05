using System;

namespace NotificationSystem.Models
{
    public abstract class EntityBase
    {
        public abstract int Id { get; set; }
        public abstract void DisplayInfo();
    }
}
