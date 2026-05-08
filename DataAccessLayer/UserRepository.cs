using System;
using System.Collections.Generic;
using System.Linq;
using NotificationSystem.Models;

namespace NotificationSystem.DataAccessLayer
{
    public class UserRepository : RepositoryBase<User>
    {
        public void AddUser(User user) => Add(user);
        public List<User> GetAllUsers() => GetAll();
        public User? GetUserById(int id) => GetById(id);
        public void DeleteUser(int id) => Delete(id);

        public void UpdateUser(User updatedUser)
        {
            var existingUser = this[updatedUser.Id];

            if (existingUser != null)
            {
                existingUser.Name = updatedUser.Name;
                existingUser.Email = updatedUser.Email;
                existingUser.PhoneNumber = updatedUser.PhoneNumber;
            }
        }
    }
}

