using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NotificationSystem.Models;

namespace NotificationSystem.DataAccessLayer
{
    public class UserRepository : RepositoryBase<User>
    {
        public override void Add(User user)
        {
            context.Users.Add(user);
            Console.WriteLine($"[Tracker] State before SaveChanges: {context.Entry(user).State}");
            context.SaveChanges();
            Console.WriteLine($"[Tracker] State after SaveChanges: {context.Entry(user).State}");
        }

        public override List<User> GetAll()
        {
            return [.. context.Users];
        }

        public override User? GetById(int id)
        {
            return context.Users.Find(id);
        }

        public override void Delete(int id)
        {
            var user = GetById(id);
            if (user != null)
            {
                context.Users.Remove(user);
                context.SaveChanges();
            }
        }

        public void UpdateUser(User user)
        {
            context.Users.Update(user);
            context.SaveChanges();
        }

        public void AddUser(User user) => Add(user);
        public List<User> GetAllUsers() => GetAll();
        public User? GetUserById(int id) => GetById(id);
        public void DeleteUser(int id) => Delete(id);
    }
}