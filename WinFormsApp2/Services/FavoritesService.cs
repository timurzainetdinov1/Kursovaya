using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2.Services
{
    public class FavoritesService
    {
        private readonly HashSet<int> _favoriteIds = new();
        private const int UserId = 1; // Идентификатор текущего пользователя

        public FavoritesService()
        {
            LoadFromDatabase();
        }

        private void LoadFromDatabase()
        {
            _favoriteIds.Clear();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                string query = "SELECT apartment_id FROM favorites WHERE user_id = @uid";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", UserId);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    _favoriteIds.Add(reader.GetInt32("apartment_id"));
                }
            }
            catch { /* В случае ошибки соединения избранное останется пустым до следующего запуска */ }
        }

        public void Add(int apartmentId)
        {
            if (_favoriteIds.Contains(apartmentId)) return;
            _favoriteIds.Add(apartmentId);

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string query = "INSERT INTO favorites (user_id, apartment_id) VALUES (@uid, @aid)";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", UserId);
                cmd.Parameters.AddWithValue("@aid", apartmentId);
                cmd.ExecuteNonQuery();
            }
            catch { /* Можно добавить MessageBox или логирование */ }
        }

        public void Remove(int apartmentId)
        {
            _favoriteIds.Remove(apartmentId);

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string query = "DELETE FROM favorites WHERE user_id = @uid AND apartment_id = @aid";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", UserId);
                cmd.Parameters.AddWithValue("@aid", apartmentId);
                cmd.ExecuteNonQuery();
            }
            catch { /* Логирование ошибки */ }
        }

        public bool IsFavorite(int apartmentId) => _favoriteIds.Contains(apartmentId);
        public IEnumerable<int> GetFavoriteIds() => _favoriteIds.ToList();
        public int GetCount() => _favoriteIds.Count;
    }
}