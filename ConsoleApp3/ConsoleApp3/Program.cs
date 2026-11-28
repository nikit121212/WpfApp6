using System;
using System.Configuration;
using System.Data.SqlClient;
using ConsoleApp3.Models;
using HashPasswords;

namespace Alex_MDK01._01_HashPassword_Test
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Регистрация пользователя";

            Console.WriteLine("Создание новой учетной записи для пользователя");
            Console.WriteLine(new string('-', 50));

            // 1. Ввод данных
            Console.Write("\nВведите имя пользователя: ");
            string firstName = Console.ReadLine()?.Trim();

            Console.Write("Введите фамилию пользователя: ");
            string lastName = Console.ReadLine()?.Trim();

            Console.Write("Введите логин пользователя: ");
            string login = Console.ReadLine()?.Trim();

            Console.Write("Введите пароль пользователя: ");
            string password = Console.ReadLine();

            // Валидация
            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                Console.WriteLine("\n❌ Все поля обязательны для заполнения!");
                Console.ReadKey();
                return;
            }

            // 2. Хеширование пароля через библиотеку
            string hashedPassword = Hash.HashPassword(password);

            Console.WriteLine($"\nХешированный пароль пользователя: {hashedPassword}");

            // 3. Поиск сотрудника в БД по ФИО (для связи User ↔ Employee)
            int employeeId = FindEmployeeId(firstName, lastName);
            if (employeeId == 0)
            {
                Console.WriteLine("\n❌ Сотрудник с таким ФИО не найден в базе данных!");
                Console.WriteLine("   Сначала добавьте сотрудника в таблицу Employee.");
                Console.ReadKey();
                return;
            }

            // 4. Создание объекта User
            User user = new User
            {
                IdEmployee = employeeId,
                Login = login,
                PasswordHash = hashedPassword,
                Role = "user"
            };

            // 5. Сохранение в БД через ADO.NET
            bool saved = SaveUserToDatabase(user);

            if (saved)
            {
                Console.WriteLine("✅ Учетная запись добавлена");
            }
            else
            {
                Console.WriteLine("❌ Ошибка при сохранении. Возможно, логин уже занят.");
            }

            Console.ReadKey();
        }

        /// <summary>
        /// Ищет id сотрудника по имени и фамилии.
        /// </summary>
        static int FindEmployeeId(string firstName, string lastName)
        {
            
            string connStr = @"Server=.\SQLEXPRESS;Database=leasing_company;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"SELECT id_employee 
                               FROM Employee 
                               WHERE first_name = @firstName 
                                 AND last_name = @lastName";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@firstName", firstName);
                    cmd.Parameters.AddWithValue("@lastName", lastName);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }

        /// <summary>
        /// Сохраняет нового пользователя в таблицу [User].
        /// </summary>
        static bool SaveUserToDatabase(User user)
        {
            
         string connStr = @"Server=.\SQLEXPRESS;Database=leasing_company;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"INSERT INTO [User] 
                              (id_employee, login, password_hash, role) 
                              VALUES 
                              (@idEmployee, @login, @passwordHash, @role)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idEmployee", user.IdEmployee);
                    cmd.Parameters.AddWithValue("@login", user.Login);
                    cmd.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
                    cmd.Parameters.AddWithValue("@role", user.Role);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }
    }
}
