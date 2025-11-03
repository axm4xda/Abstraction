using System;

namespace Abstraction.Models
{
    public class Group
    {
        public string GroupNo { get; set; }
        public int StudentLimit { get; set; }
        private Student[] Students;
        private int studentCount = 0;

        public Group(string groupNo, int studentLimit)
        {
            if (!CheckGroupNo(groupNo))
            {
                Console.WriteLine("Invalid group number format! Correct format: 2 uppercase letters + 3 digits (e.g., AB123).");
                return;
            }

            if (studentLimit < 5 || studentLimit > 18)
            {
                Console.WriteLine("Student limit must be between 5 and 18!");
                return;
            }

            GroupNo = groupNo.ToUpper();
            StudentLimit = studentLimit;
            Students = new Student[studentLimit];

            Console.WriteLine($"New group created: {GroupNo} (Limit: {StudentLimit})");
        }

        public static bool CheckGroupNo(string groupNo)
        {
            if (string.IsNullOrWhiteSpace(groupNo) || groupNo.Length != 5)
                return false;

            string letters = groupNo.Substring(0, 2);
            string digits = groupNo.Substring(2, 3);

            bool lettersOk = true;
            bool digitsOk = true;

            for (int i = 0; i < letters.Length; i++)
            {
                if (!(letters[i] >= 'A' && letters[i] <= 'Z'))
                {
                    lettersOk = false;
                    break;
                }
            }

            for (int i = 0; i < digits.Length; i++)
            {
                if (!(digits[i] >= '0' && digits[i] <= '9'))
                {
                    digitsOk = false;
                    break;
                }
            }

            return lettersOk && digitsOk;
        }

        public void AddStudent(Student student)
        {
            if (studentCount >= StudentLimit)
            {
                Console.WriteLine($"Group is full! Limit = {StudentLimit}");
                return;
            }

            Students[studentCount] = student;
            studentCount++;

            Console.WriteLine($"Student added successfully! ({studentCount}/{StudentLimit})");
        }

        public Student GetStudent(int id)
        {
            for (int i = 0; i < studentCount; i++)
            {
                if (Students[i] != null && Students[i].Id == id)
                {
                    return Students[i];
                }
            }

            Console.WriteLine($"No student found with ID: {id}");
            return null;
        }

        public Student[] GetAllStudents()
        {
            if (studentCount == 0)
            {
                Console.WriteLine("There are no students in the group yet.");
            }

            Student[] currentStudents = new Student[studentCount];
            for (int i = 0; i < studentCount; i++)
            {
                currentStudents[i] = Students[i];
            }

            return currentStudents;
        }
    }
}
