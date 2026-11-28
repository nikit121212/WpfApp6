using System;

namespace ConsoleApp3.Models
{
    public class User
    {
        public int IdUser { get; set; }
        public int IdEmployee { get; set; }   // FK → Employee
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }

        // Поля для ввода (не из БД)
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PlainPassword { get; set; }
    }
}