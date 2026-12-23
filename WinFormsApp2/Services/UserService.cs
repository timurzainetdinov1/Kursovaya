using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp2.Models;


namespace WinFormsApp2.Services
{
    public class UserService
    {
        public User CurrentUser { get; private set; } = new User
        {
            Id = 1,
            Name = "Александр Петров",
            Email = "alex.petrov@email.com",
            Phone = "+7 (999) 123-45-67"
        };

        public void UpdateProfile(string name, string email, string phone)
        {
            CurrentUser.Name = name;
            CurrentUser.Email = email;
            CurrentUser.Phone = phone;
        }
        public User? Login(string username, string password)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string query = "SELECT * FROM users WHERE username = @u AND password = @p LIMIT 1";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new User
                    {
                        Id = reader.GetInt32("id"),
                        Username = reader.GetString("username"),
                        Role = Enum.Parse<UserRole>(reader.GetString("role"), true)
                    };
                }
                return null;
            }
            catch { return null; }
        }
    }
}