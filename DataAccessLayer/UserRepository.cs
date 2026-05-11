using System;
using System.Collections.Generic;
using Npgsql;
using NotificationSystem.Models;

namespace NotificationSystem.DataAccessLayer
{
    public class UserRepository : RepositoryBase<User>
    {
        public override void Add(User user)
        {
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand("INSERT INTO Users (Name, Email, PhoneNumber) VALUES (@n, @e, @p) RETURNING Id", conn);
            cmd.Parameters.AddWithValue("n", user.Name);
            cmd.Parameters.AddWithValue("e", user.Email);
            cmd.Parameters.AddWithValue("p", user.PhoneNumber);
            user.Id = (int)cmd.ExecuteScalar()!;
        }

        public override List<User> GetAll()
        {
            var users = new List<User>();
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand("SELECT * FROM Users", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var user = new User(reader.GetString(1), reader.GetString(2), reader.GetString(3))
                {
                    Id = reader.GetInt32(0)
                };
                users.Add(user);
            }
            return users;
        }

        public override User? GetById(int id)
        {
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand("SELECT * FROM Users WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User(reader.GetString(1), reader.GetString(2), reader.GetString(3))
                {
                    Id = reader.GetInt32(0)
                };
            }
            return null;
        }

        public override void Delete(int id)
        {
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand("DELETE FROM Users WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

        public void UpdateUser(User user)
        {
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand("UPDATE Users SET Name = @n, Email = @e, PhoneNumber = @p WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("n", user.Name);
            cmd.Parameters.AddWithValue("e", user.Email);
            cmd.Parameters.AddWithValue("p", user.PhoneNumber);
            cmd.Parameters.AddWithValue("id", user.Id);
            cmd.ExecuteNonQuery();
        }

        public void AddUser(User user) => Add(user);
        public List<User> GetAllUsers() => GetAll();
        public User? GetUserById(int id) => GetById(id);
        public void DeleteUser(int id) => Delete(id);
    }
}

