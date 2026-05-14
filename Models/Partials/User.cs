namespace NotificationSystem.Models
{
    public partial class User
    {
        public User() { }

        public User(string name, string email, string phoneNumber)
        {
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
        }

        public override string ToString()
        {
            return $"User: {Name} ({Email})";
        }
    }
}
