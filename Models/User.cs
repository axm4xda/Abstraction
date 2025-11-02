using System;
using System.Linq;

namespace Abstraction.Models
{
    public class User : Account, IPerson
    {
        private static int _idCounter = 1;
        public int Id { get; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        private string _password;

        public string Password
        {
            get => _password;
            set => _password = value;
        }

        public User(string fullname, string email, string password)
        {
            //Id = _idCounter++;
            Fullname = fullname;
            Email = email;
            Password = password;
        }

        public override bool PasswordChecker(string password)
        {
            return password.Length >= 8 &&
                   password.Any(char.IsUpper) &&
                   password.Any(char.IsLower) &&
                   password.Any(char.IsDigit);
        }

        public void ShowInfo()
        {
            Console.WriteLine($"ID: {Id}, Fullname: {Fullname}, Email: {Email},");
        }
    }
}
