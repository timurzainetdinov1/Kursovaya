using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2.Services
{
    public static class DatabaseHelper
    {
        // ВАЖНО: Вставь сюда свой пароль от MySQL (обычно root, если не менял)
        // Если ставил пароль при установке, впиши его вместо ""
        private const string ConnectionString = "Server=localhost;Database=lab3_rent_db;Uid=root;Pwd=root;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}