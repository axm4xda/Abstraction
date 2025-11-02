using Abstraction.Models;
using System.Collections.Generic;
using System.Text;
using System;
using System.Linq;

namespace OOP_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Create a User ===");

            string fullname;
            do
            {
                Console.Write("Fullname: ");
                fullname = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(fullname) || fullname.Any(char.IsDigit))
                {
                    Console.WriteLine("Invalid fullname! Try again.\n");
                }

            } while (string.IsNullOrWhiteSpace(fullname) || fullname.Any(char.IsDigit));


            string email;
            do
            {
                Console.Write("Email: ");
                email = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
                {
                    Console.WriteLine("Invalid email! Must contain '@' and '.' Try again.\n");
                }

            } while (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."));


            double point;
            while (true)
            {
                Console.Write("Point (0-100): ");
                string pointInput = Console.ReadLine();

                if (double.TryParse(pointInput, out point))
                {
                    if (point >= 0 && point <= 100)
                        break;  
                }

                Console.WriteLine("Invalid number! Must be a number between 0 and 100. Try again.\n");
            }


            string password;
            while (true)
            {
                Console.Write("Password: ");
                password = Console.ReadLine();

                var testUser = new User(fullname, email, password);
                if (testUser.PasswordChecker(password))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Password does not meet requirements! It must contain:");
                    Console.WriteLine("   - At least 8 characters");
                    Console.WriteLine("   - At least one uppercase letter");
                    Console.WriteLine("   - At least one lowercase letter");
                    Console.WriteLine("   - At least one digit\n");
                }
            }

            User user = new User(fullname, email, password);

            Student selfStudent = new Student(fullname, point);

            Console.WriteLine("\nUser created successfully!");
            selfStudent.ShowInfo();

            Group group = null;

            while (true)
            {
                Console.WriteLine("\n=== Main Menu ===");
                Console.WriteLine("1. Show user info");
                Console.WriteLine("2. Create new group");
                Console.WriteLine("0. Exit");

                Console.Write("Choose: ");
                string input = Console.ReadLine();

                if (input == "0")
                {
                    Console.WriteLine("Program ended.");
                    break;
                }

                if (input == "1")
                {
                    user.ShowInfo();
                    Console.WriteLine($"User's Point: {point}");
                }
                else if (input == "2")
                {
                    group = CreateGroup();
                    if (group != null)
                    {
                        GroupMenu(group);
                    }
                }
                else
                {
                    Console.WriteLine("Invalid choice! Try again.");
                }
            }
        }

        static Group CreateGroup()
        {
            while (true)
            {
                Console.Write("Group No (e.g., AB123): ");
                string groupNo = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(groupNo))
                {
                    Console.WriteLine("Group number cannot be empty! Try again.");
                    continue;
                }

                if (!Group.CheckGroupNo(groupNo))
                {
                    Console.WriteLine("Group number format is invalid! Try again.");
                    continue;
                }

                Console.Write("Student Limit (5-18): ");
                string limitInput = Console.ReadLine();

                if (!int.TryParse(limitInput, out int limit) || limit < 5 || limit > 18)
                {
                    Console.WriteLine("Student limit must be a number between 5 and 18! Try again.");
                    continue;
                }

                Group group = new Group(groupNo, limit);
                Console.WriteLine("Group created successfully!");
                return group;
            }

        }


        static void GroupMenu(Group group)
        {
            while (true)
            {
                Console.WriteLine("\n=== Group Menu ===");
                Console.WriteLine("1. Show all students");
                Console.WriteLine("2. Get student by id");
                Console.WriteLine("3. Add student");
                Console.WriteLine("0. Back to main menu");
                Console.Write("Choose: ");
                string opt = Console.ReadLine();

                if (opt == "0") break;

                switch (opt)
                {
                    case "1":
                        var all = group.GetAllStudents();
                        if (all.Length == 0)
                            Console.WriteLine("No students in this group yet.");
                        else
                            foreach (var s in all) s.ShowInfo();
                        break;

                    case "2":
                        Console.Write("Enter student ID: ");
                        string idInput = Console.ReadLine();
                        if (int.TryParse(idInput, out int id))
                        {
                            var st = group.GetStudent(id);
                            if (st != null)
                                st.ShowInfo();
                            else
                                Console.WriteLine("Student not found!");
                        }
                        else
                            Console.WriteLine("Invalid ID format!");
                        break;

                    case "3":
                        Console.Write("Fullname: ");
                        string sname = Console.ReadLine();
                        double point;
                        while (true)
                        {
                            Console.Write("Point: ");
                            string pointInput = Console.ReadLine();
                            if (double.TryParse(pointInput, out point))
                                break;
                            Console.WriteLine("Invalid number! Try again.");
                        }

                        Student st1 = new Student(sname, point);
                        group.AddStudent(st1);
                        break;

                    default:
                        Console.WriteLine("Invalid option! Try again.");
                        break;
                }
            }
        }
    }
}
