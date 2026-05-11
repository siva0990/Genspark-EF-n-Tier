using System;
using System.Collections.Generic;
using Npgsql;
using NotificationSystem.Models;

namespace NotificationSystem.DataAccessLayer
{
    public class NotificationRepository : RepositoryBase<Notification>
    {
        public override void Add(Notification n)
        {
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand("INSERT INTO Notifications (UserId, Message, SentDate, Channel) VALUES (@u, @m, @d, @c) RETURNING Id", conn);
            cmd.Parameters.AddWithValue("u", n.UserId);
            cmd.Parameters.AddWithValue("m", n.Message);
            cmd.Parameters.AddWithValue("d", n.SentDate);
            cmd.Parameters.AddWithValue("c", n.Channel);
            n.Id = (int)cmd.ExecuteScalar()!;
        }

        public override List<Notification> GetAll()
        {
            var list = new List<Notification>();
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand("SELECT * FROM Notifications", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Notification(reader.GetInt32(1), reader.GetString(2), reader.GetString(4))
                {
                    Id = reader.GetInt32(0),
                    SentDate = reader.GetDateTime(3)
                });
            }
            return list;
        }

        public override Notification? GetById(int id)
        {
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand("SELECT * FROM Notifications WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Notification(reader.GetInt32(1), reader.GetString(2), reader.GetString(4))
                {
                    Id = reader.GetInt32(0),
                    SentDate = reader.GetDateTime(3)
                };
            }
            return null;
        }

        public override void Delete(int id)
        {
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand("DELETE FROM Notifications WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Notification> GetAllNotificationsWithUserNames()
        {
            var list = new List<Notification>();
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand(@"
                SELECT n.*, u.Name as UserName 
                FROM Notifications n 
                JOIN Users u ON n.UserId = u.Id", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Notification(reader.GetInt32(1), reader.GetString(2), reader.GetString(4))
                {
                    Id = reader.GetInt32(0),
                    SentDate = reader.GetDateTime(3),
                    UserName = reader.GetString(5)
                });
            }
            return list;
        }

        public void SaveNotification(Notification notification) => Add(notification);
        public List<Notification> GetAllNotifications() => GetAll();

        public List<Notification> GetNotificationsByUserId(int userId)
        {
            var list = new List<Notification>();
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand("SELECT * FROM Notifications WHERE UserId = @id", conn);
            cmd.Parameters.AddWithValue("id", userId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Notification(reader.GetInt32(1), reader.GetString(2), reader.GetString(4))
                {
                    Id = reader.GetInt32(0),
                    SentDate = reader.GetDateTime(3)
                });
            }
            return list;
        }
    }
}

