using System;
using NotificationSystem.BusinessLayer;
using NotificationSystem.Models;
using NotificationSystem.DataAccessLayer;
using NotificationSystem.Interfaces;
using NotificationSystem.NotificationSenders;
using System.Collections.Generic;


namespace NotificationSystem.Presentation
{
    class Program
    {
        private readonly NotificationService _service;

        public Program()
        {
            var userRepo = new UserRepository();
            var notificationRepo = new NotificationRepository();
            var senders = new Dictionary<string, INotificationSender>(StringComparer.OrdinalIgnoreCase)
            {
                { "Email", new EmailNotificationSender() },
                { "SMS", new SmsNotificationSender() }
            };


            _service = new NotificationService(userRepo, notificationRepo, senders);
        }

        static void Main()
        {
            new Program().Run();
        }



        public void Run()
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("=== SIMPLE NOTIFICATION SYSTEM ===");
                    Console.WriteLine("1. Manage Users");
                    Console.WriteLine("2. Send Notification");
                    Console.WriteLine("3. View Sent Notifications");
                    Console.WriteLine("4. Exit");
                    Console.Write("Select an option: ");

                    string choice = Console.ReadLine() ?? "";
                    switch (choice)
                    {
                        case "1": ManageUsers(); break;
                        case "2": SendNotification(); break;
                        case "3": ViewNotifications(); break;
                        case "4": return;
                        default:
                            Console.WriteLine("Invalid choice. Press any key...");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nAn unexpected error occurred: {ex.Message}");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private void ManageUsers()
        {
            Console.Clear();
            Console.WriteLine("--- Manage Users ---");
            Console.WriteLine("1. Add Single User\n2. Update User\n3. Delete Single User\n4. Delete Multiple Users\n5. View All Users\n6. Back");
            Console.Write("Select an option: ");

            Action? action = Console.ReadLine() switch
            {
                "1" => AddUser,
                "2" => UpdateUser,
                "3" => DeleteUser,
                "4" => DeleteMultipleUsers,
                "5" => ViewAllUsers,
                _ => null
            };
            action?.Invoke();

            if (action != null)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }


        private void AddUser()
        {
            string name = ReadValidatedInput("Enter Name: ", s => !string.IsNullOrWhiteSpace(s), "Please enter name")!;
            string email = ReadValidatedInput("Enter Email: ", s => s.Contains('@'), "Please enter valid email")!;
            string phone = ReadValidatedInput("Enter Phone (10 digits): ", s => s.Length == 10 && long.TryParse(s, out _), "Please enter 10 digit phone number")!;
            
            Console.WriteLine(_service.AddUser(new User(name, email, phone)));
        }




        private void UpdateUser()
        {
            Console.Write("Enter User ID to update: ");
            if (int.TryParse(Console.ReadLine(), out int updateId))
            {
                var user = _service.GetUserById(updateId);
                if (user == null) { Console.WriteLine("User not found."); return; }

                user.Name = ReadValidatedInput($"Enter New Name [{user.Name}] (Enter to skip): ", 
                    s => string.IsNullOrEmpty(s) || !string.IsNullOrWhiteSpace(s), "Please enter name", true) ?? user.Name;

                user.Email = ReadValidatedInput($"Enter New Email [{user.Email}] (Enter to skip): ", 
                    s => string.IsNullOrEmpty(s) || s.Contains('@'), "Please enter valid email", true) ?? user.Email;

                user.PhoneNumber = ReadValidatedInput($"Enter New Phone [{user.PhoneNumber}] (Enter to skip): ", 
                    s => string.IsNullOrEmpty(s) || (s.Length == 10 && long.TryParse(s, out _)), "Please enter 10 digit phone number", true) ?? user.PhoneNumber;


                Console.WriteLine(_service.UpdateUser(user));
            }
        }


        private void DeleteUser()
        {
            Console.Write("Enter User ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int deleteId))
                Console.WriteLine(_service.DeleteUser(deleteId));
        }

        private void DeleteMultipleUsers()
        {
            Console.Write("Enter User IDs (comma-separated, e.g., 1,2,3): ");
            string input = Console.ReadLine() ?? "";
            var ids = input.Split(',').Select(s => int.TryParse(s.Trim(), out int id) ? id : -1).Where(id => id != -1).ToList();
            Console.WriteLine(_service.DeleteUsers(ids));
        }

        private void ViewAllUsers()
        {
            var users = _service.GetAllUsers();
            Console.WriteLine("\nID | Name | Email | Phone");
            foreach (var u in users)
                Console.WriteLine($"{u.Id} | {u.Name} | {u.Email} | {u.PhoneNumber}");
        }

        private void SendNotification()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("--- Send Notification ---");
                Console.Write("Enter User ID: ");
                if (!int.TryParse(Console.ReadLine(), out int userId)) return;

                Console.WriteLine("Type: 1.Email, 2.SMS, 3.Both");
                string typeChoice = Console.ReadLine() ?? "";
                string type = typeChoice switch
                {
                    "1" => "Email",
                    "2" => "SMS",
                    "3" => "Both",
                    _ => ""
                };

                if (string.IsNullOrEmpty(type)) { Console.WriteLine("Invalid type."); return; }

                Console.Write("Message: ");
                string message = Console.ReadLine() ?? "";

                Console.WriteLine(_service.SendNotification(userId, type, message));
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
            
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }

        private void ViewNotifications()
        {
            Console.Clear();
            Console.WriteLine("--- Notifications ---");
            Console.WriteLine("1. View All");
            Console.WriteLine("2. View Single User");
            Console.WriteLine("3. View Multiple Users");
            Console.Write("Selection: ");
            
            string choice = Console.ReadLine() ?? "";
            var notes = choice switch
            {
                "1" => _service.GetAllNotifications(),
                "2" => GetSingleUserNotes(),
                "3" => GetMultipleUserNotes(),
                _ => []
            };

            DisplayNotifications(notes);
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }

        private List<Notification> GetSingleUserNotes()
        {
            Console.Write("Enter User ID: ");
            return int.TryParse(Console.ReadLine(), out int id) ? _service.GetUserNotifications(id) : [];
        }

        private List<Notification> GetMultipleUserNotes()
        {
            Console.Write("Enter User IDs (comma-separated): ");
            string input = Console.ReadLine() ?? "";
            var ids = input.Split(',').Select(s => int.TryParse(s.Trim(), out int id) ? id : -1).Where(id => id != -1).ToList();
            return _service.GetMultipleUsersNotifications(ids);
        }

        private static void DisplayNotifications(List<Notification> notes)
        {
            if (notes.Count == 0) { Console.WriteLine("No notifications found."); return; }
            Console.WriteLine("\nUser ID | Date | Channel | Message");
            foreach (var n in notes)
                Console.WriteLine($"{n.UserId} | {n.SentDate:yyyy-MM-dd HH:mm} | {n.Channel} | {n.Message}");
        }

        private static string? ReadValidatedInput(string prompt, Func<string, bool> validator, string error, bool isOptional = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                if (isOptional && string.IsNullOrWhiteSpace(input)) return null;
                if (validator(input)) return input;
                Console.WriteLine($"{error}");

            }
        }
    }
}


