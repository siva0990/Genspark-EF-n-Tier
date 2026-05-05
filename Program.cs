using System;
using NotificationSystem.Interfaces;
using NotificationSystem.Models;
using NotificationSystem.Services;
using System.Linq;

namespace NotificationSystem
{
    class Program
    {
        private static UserManager _userManager = new UserManager();

        static void Main()
        {
            Console.WriteLine("Notification System");
            while (true)
            {
                Console.WriteLine("\n--- Main Menu ---");
                Console.WriteLine("1. Manage Users (CRUD)");
                Console.WriteLine("2. Send One-Time Notification");
                Console.WriteLine("3. Send Notification to Managed User");
                Console.WriteLine("4. Exit");
                Console.Write("Select an option: ");
                string? choice = Console.ReadLine();

                if (choice == "1")
                {
                    ManageUsersLoop();
                }
                else if (choice == "2")
                {
                    User user = GetUserDetails();
                    Notification notification = GetNotificationDetails();

                    if (!SendSelectedNotification(user, notification))
                        break;
                }
                else if (choice == "3")
                {
                    _userManager.ViewUsers();
                    Console.Write("Enter User ID to send notification (or 0 to cancel): ");
                    if (int.TryParse(Console.ReadLine(), out int id) && id != 0)
                    {
                        User? user = _userManager[id];
                        if (user != null)
                        {
                            Notification notification = GetNotificationDetails();
                            SendSelectedNotification(user, notification);
                        }
                        else
                        {
                            Console.WriteLine("User not found.");
                        }
                    }
                }
                else if (choice == "4")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option. Please enter 1-4.");
                }
            }
            Console.WriteLine("Exiting...");
        }

        static void ManageUsersLoop()
        {
            while (true)
            {
                Console.WriteLine("\n--- Manage Users ---");
                Console.WriteLine("1. Add User");
                Console.WriteLine("2. View Users (All / Single / Multiple)");
                Console.WriteLine("3. Update User");
                Console.WriteLine("4. Delete User (Single / Multiple / All)");
                Console.WriteLine("5. View User History");
                Console.WriteLine("6. Back to Main Menu");
                Console.Write("Select an option: ");
                string? choice = Console.ReadLine();

                if (choice == "1")
                {
                    User user = GetUserDetails();
                    _userManager.AddUser(user);
                }
                else if (choice == "2")
                {
                    Console.WriteLine("1. View All Users");
                    Console.WriteLine("2. View Single User");
                    Console.WriteLine("3. View Multiple Specific Users");
                    Console.Write("Select an option: ");
                    string? viewChoice = Console.ReadLine();

                    if (viewChoice == "1")
                    {
                        _userManager.ViewUsers();
                    }
                    else if (viewChoice == "2")
                    {
                        Console.Write("Enter User ID to view: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            User? user = _userManager[id];
                            if (user != null)
                                user.DisplayInfo();
                            else
                                Console.WriteLine("User not found.");
                        }
                    }
                    else if (viewChoice == "3")
                    {
                        Console.Write("Enter User IDs to view (comma separated, e.g., 1,2,3): ");
                        string? idsInput = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(idsInput))
                        {
                            var idStrings = idsInput.Split(',');
                            foreach (var idStr in idStrings)
                            {
                                if (int.TryParse(idStr.Trim(), out int id))
                                {
                                    User? user = _userManager[id];
                                    if (user != null)
                                        user.DisplayInfo();
                                    else
                                        Console.WriteLine($"User {id} not found.");
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid option.");
                    }
                }
                else if (choice == "3")
                {
                    Console.Write("Enter User ID to update: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        User? user = _userManager[id];
                        if (user != null)
                        {
                            UpdateUserFlow(user);
                        }
                        else
                        {
                            Console.WriteLine("User not found.");
                        }
                    }
                }
                else if (choice == "4")
                {
                    Console.WriteLine("1. Delete Single User");
                    Console.WriteLine("2. Delete Multiple Users");
                    Console.WriteLine("3. Delete All Users");
                    Console.Write("Select an option: ");
                    string? delChoice = Console.ReadLine();

                    if (delChoice == "1")
                    {
                        Console.Write("Enter User ID to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            _userManager.DeleteUser(id);
                        }
                    }
                    else if (delChoice == "2")
                    {
                        Console.Write("Enter User IDs to delete (comma separated, e.g., 1,2,3): ");
                        string? idsInput = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(idsInput))
                        {
                            var idStrings = idsInput.Split(',');
                            foreach (var idStr in idStrings)
                            {
                                if (int.TryParse(idStr.Trim(), out int id))
                                {
                                    _userManager.DeleteUser(id);
                                }
                            }
                        }
                    }
                    else if (delChoice == "3")
                    {
                        Console.Write("Are you sure you want to delete ALL users? (yes/no): ");
                        if (Console.ReadLine()?.ToLower() == "yes")
                        {
                            var allUsers = _userManager.GetAll().ToList();
                            foreach (var u in allUsers)
                            {
                                _userManager.DeleteUser(u.Id);
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid option.");
                    }
                }
                else if (choice == "5")
                {
                    Console.Write("Enter User ID to view history: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        User? user = _userManager[id];
                        
                        if (user != null)
                        {
                            Console.WriteLine($"\n--- History for {user.Name} ---");
                            
                            if (user.NotificationHistory.Count == 0)
                            {
                                Console.WriteLine("No notifications sent to this user yet.");
                            }
                            else
                            {
                                foreach (var n in user.NotificationHistory)
                                {
                                    Console.WriteLine($"[{n.SentDate:yyyy-MM-dd HH:mm:ss}] [{n.Channel}] {n.Message}");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("User not found.");
                        }
                    }
                }
                else if (choice == "6")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option.");
                }
            }
        }

        static void UpdateUserFlow(User existingUser)
        {
            Console.WriteLine("\n[Leave blank to keep existing value]");

            Console.Write($"Enter new full name [{existingUser.Name}]: ");
            string? nameInput = Console.ReadLine();
            string name = existingUser.Name;
            if (!string.IsNullOrWhiteSpace(nameInput))
            {
                name = nameInput;
            }

            string email = existingUser.Email;
            while (true)
            {
                Console.Write($"Enter new email address [{existingUser.Email}]: ");
                string? emailInput = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(emailInput)) break;

                if (!emailInput.Contains('@'))
                {
                    Console.WriteLine("Email must contain '@'.");
                }
                else
                {
                    email = emailInput;
                    break;
                }
            }

            string existingPhoneRaw = existingUser.PhoneNumber;
            if (existingPhoneRaw.StartsWith("+91 "))
            {
                existingPhoneRaw = existingPhoneRaw.Substring(4);
            }
            string phone = existingPhoneRaw;
            while (true)
            {
                Console.Write($"Enter new contact number (10 digits) [{existingPhoneRaw}]: ");
                string? phoneInput = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(phoneInput)) break;

                if (phoneInput.Length != 10 || !long.TryParse(phoneInput, out _))
                {
                    Console.WriteLine("Phone must be exactly 10 digits.");
                }
                else
                {
                    phone = phoneInput;
                    break;
                }
            }

            _userManager.UpdateUser(existingUser.Id, name, email, "+91 " + phone);
        }

        static User GetUserDetails()
        {
            string name = "";
            while (true)
            {
                Console.Write("Enter your full name: ");
                name = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(name)) break;
                Console.WriteLine("Name is required.");
            }

            string email = "";
            while (true)
            {
                Console.Write("Enter your email address: ");
                email = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(email))
                {
                    Console.WriteLine("Email is required.");
                }
                else if (!email.Contains('@'))
                {
                    Console.WriteLine("Email must contain '@'.");
                }
                else
                {
                    break;
                }
            }

            string phone = "";
            while (true)
            {
                Console.Write("Enter your contact number (10 digits): ");
                phone = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(phone))
                {
                    Console.WriteLine("Phone number is required.");
                }
                else if (phone.Length != 10 || !long.TryParse(phone, out _))
                {
                    Console.WriteLine("Phone must be exactly 10 digits.");
                }
                else
                {
                    break;
                }
            }

            return new User(name, email, "+91 " + phone);
        }

        static Notification GetNotificationDetails()
        {
            string message = "";
            while (true)
            {
                Console.Write("Enter the message content: ");
                message = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(message)) break;
                Console.WriteLine("Message content is required.");
            }
            return new Notification(message);
        }

        static bool SendSelectedNotification(User user, Notification notification)
        {
            while (true)
            {
                Console.WriteLine("\n[1] Email  [2] SMS  [3] Both  [4] Exit");
                Console.Write("Select delivery channel: ");
                string choice = Console.ReadLine() ?? "1";

                if (choice == "4") return false;

                if (choice == "1") { notification.Channel = "Email"; DispatchMessage(user, notification, new EmailNotification()); return true; }
                if (choice == "2") { notification.Channel = "SMS"; DispatchMessage(user, notification, new SmsNotification()); return true; }
                if (choice == "3") { notification.Channel = "Both (Email & SMS)"; DispatchMessage(user, notification, new BothNotification()); return true; }

                Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.");
            }
        }

        static void DispatchMessage(User user, Notification notification, INotificationSender sender)
        {
            var service = new NotificationService(sender);
            service.NotifyUser(user, notification);
            user.NotificationHistory.Add(notification);
        }
    }
}
