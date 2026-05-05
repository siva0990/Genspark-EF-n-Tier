using System;
using NotificationSystem.Models;

namespace NotificationSystem.Services
{
    public class UserManager : Repository<User>
    {
        public void AddUser(User user)
        {
            Add(user);
        }

        public void ViewUsers()
        {
            DisplayAll();
        }

        public void UpdateUser(int id, string name, string email, string phone)
        {
            User? user = GetById(id);
            if (user != null)
            {
                user.Name = name;
                user.Email = email;
                user.PhoneNumber = phone;
                Update(user);
                Console.WriteLine("User updated successfully.");
            }
            else
            {
                Console.WriteLine("User not found.");
            }
        }

        public void DeleteUser(int id)
        {
            Delete(id);
        }
    }
}
