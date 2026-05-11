using System;
using System.Collections.Generic;
using System.Linq;
using NotificationSystem.DataAccessLayer;
using NotificationSystem.Interfaces;
using NotificationSystem.Models;
using NotificationSystem.NotificationSenders;

namespace NotificationSystem.BusinessLayer
{
    public class NotificationService(UserRepository userRepo, NotificationRepository nRepo, Dictionary<string, INotificationSender> senders)
    {
        private readonly UserRepository _userRepo = userRepo;
        private readonly NotificationRepository _notificationRepo = nRepo;
        private readonly Dictionary<string, INotificationSender> _senders = senders;





        public string AddUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name)) 
                return "Error: Name cannot be empty.";
            
            if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains('@'))
                return "Error: Invalid email format.";

            if (string.IsNullOrWhiteSpace(user.PhoneNumber) || user.PhoneNumber.Length != 10 || !user.PhoneNumber.All(char.IsDigit))
                return "Error: Phone number must be exactly 10 digits.";

            _userRepo.AddUser(user);
            return "User added successfully.";
        }

        public List<User> GetAllUsers() => _userRepo.GetAllUsers();

        public User? GetUserById(int id) => _userRepo.GetUserById(id);

        public string UpdateUser(User user)
        {
            var existing = _userRepo.GetUserById(user.Id);
            if (existing == null) return "User not found.";



            if (string.IsNullOrWhiteSpace(user.Name)) 
                return "Error: Name cannot be empty.";
            
            if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains('@'))
                return "Error: Invalid email format.";

            if (string.IsNullOrWhiteSpace(user.PhoneNumber) || user.PhoneNumber.Length != 10 || !user.PhoneNumber.All(char.IsDigit))
                return "Error: Phone number must be 10 digits.";

            _userRepo.UpdateUser(user);
            return "User updated successfully.";
        }

        public string DeleteUser(int id)
        {
            var existing = _userRepo.GetUserById(id);
            if (existing == null) return "User not found.";
            _userRepo.DeleteUser(id);
            return "User deleted successfully.";
        }

        public string SendNotification(int userId, string type, string message)
        {
            var user = _userRepo.GetUserById(userId);
            if (user == null) return "User not found.";

            if (string.IsNullOrWhiteSpace(message)) return "Message should not be empty.";
            if (message.Length < 5) return "Message length should be at least 5 characters.";

            List<string> channelsToSend = [];
            if (type.Equals("Both", StringComparison.OrdinalIgnoreCase))
            {
                channelsToSend.Add("Email");
                channelsToSend.Add("SMS");
            }
            else
            {
                channelsToSend.Add(type);
            }

            foreach (var channel in channelsToSend)
            {
                if (!_senders.ContainsKey(channel)) continue;

                if (channel.Equals("Email", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(user.Email))
                    return "Email notification requires a valid email address.";

                if (channel.Equals("SMS", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(user.PhoneNumber))
                        return "SMS notification requires a valid phone number.";
                    if (message.Length > 160)
                        return "SMS message should not exceed 160 characters.";
                }

                var notification = new Notification(user.Id, message, channel);
                _senders[channel].Send(user, notification);
                _notificationRepo.SaveNotification(notification);
                


                user.NotificationHistory.Add(notification);
            }

            return "Notification process completed.";
        }

        public string DeleteUsers(List<int> ids)
        {
            try
            {
                var usersToDelete = ids.Select(id => _userRepo.GetUserById(id))
                                      .Where(u => u != null)
                                      .ToList();

                usersToDelete.ForEach(u => _userRepo.DeleteUser(u!.Id));
                
                return $"{usersToDelete.Count} users deleted successfully.";
            }
            catch (Exception ex)
            {
                return $"Error deleting users: {ex.Message}";
            }
        }


        public List<Notification> GetAllNotifications() => _notificationRepo.GetAllNotifications();

        public List<Notification> GetAllNotificationsWithDetails()
        {
            return _notificationRepo.GetAllNotificationsWithUserNames();
        }

        public List<Notification> GetUserNotifications(int userId)
        {
            return _notificationRepo.GetNotificationsByUserId(userId);
        }

        public List<Notification> GetMultipleUsersNotifications(List<int> userIds)
        {
            return [.. _notificationRepo.GetAllNotifications().Where(n => userIds.Contains(n.UserId))];
        }


    }
}
