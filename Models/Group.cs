using System;
using System.Linq;

namespace Abstraction.Models
{
    public class Group
    {
        public string GroupNo { get; set; }
        public int StudentLimit { get; set; }
        private Student[] Students;

        public Group(string groupNo, int studentLimit)
        {
            if (!CheckGroupNo(groupNo))
                throw new Exception("Group number format is invalid! Must be 2 uppercase letters + 3 digits (e.g., AB123).");
            if (studentLimit < 5 || studentLimit > 18)
                throw new Exception("Student limit must be between 5 and 18!");

            GroupNo = groupNo.ToUpper();
            StudentLimit = studentLimit;
            Students = new Student[0];
        }

        public static bool CheckGroupNo(string groupNo)
        {
            if (string.IsNullOrWhiteSpace(groupNo) || groupNo.Length != 5) return false;

            string letters = groupNo.Substring(0, 2);
            string digits = groupNo.Substring(2, 3);

            return letters.All(char.IsUpper) && digits.All(char.IsDigit);
        }


        public void AddStudent(Student student)
        {
            if (Students.Length >= StudentLimit)
            {
                Console.WriteLine($"❌ Group is full! Limit = {StudentLimit}");
                return;
            }

            Array.Resize(ref Students, Students.Length + 1);
            Students[^1] = student;
            Console.WriteLine($"✅ Student added successfully! ({Students.Length}/{StudentLimit})");
        }
        public Student GetStudent(int id)
        {
            return Students.FirstOrDefault(s => s.Id == id);
        }

        public Student[] GetAllStudents()
        {
            return Students;
        }
    }
}
