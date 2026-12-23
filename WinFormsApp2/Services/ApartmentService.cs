using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp2.Models;

namespace WinFormsApp2.Services
{
    public class ApartmentService
    {
        private readonly List<Apartment> _apartments = new();

        public ApartmentService()
        {
            // При запуске загружаем данные из Базы Данных
            LoadFromDatabase();
        }

        // Метод загрузки из MySQL
        private void LoadFromDatabase()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                string query = "SELECT * FROM apartments ORDER BY id ASC";
                using var cmd = new MySqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                _apartments.Clear();
                while (reader.Read())
                {
                    var apartment = new Apartment
                    {
                        Id = reader.GetInt32("id"),
                        Title = reader.GetString("title"),
                        Address = reader.GetString("address"),
                        District = reader.GetString("district"),
                        City = reader.GetString("city"),
                        Price = reader.GetDecimal("price"),
                        Rooms = reader.GetInt32("rooms"),
                        Area = reader.GetDouble("area"),
                        Description = reader.GetString("description"),
                        OwnerName = reader.GetString("owner_name"),
                        OwnerContact = reader.GetString("owner_contact"),
                        HousingType = reader.GetString("housing_type"),
                        Views = reader.GetInt32("views"),
                        CreatedAt = reader.GetDateTime("created_at"),
                        OwnerId = reader.GetInt32("owner_id"),
                        ImagePath = reader.IsDBNull(reader.GetOrdinal("image_path")) ?
                            string.Empty : reader.GetString("image_path")
                    };

                    // Загружаем изображение из файла
                    if (!string.IsNullOrEmpty(apartment.ImagePath))
                    {
                        try
                        {
                            // Пробуем загрузить по полному пути
                            if (File.Exists(apartment.ImagePath))
                            {
                                apartment.Image = Image.FromFile(apartment.ImagePath);
                                System.Diagnostics.Debug.WriteLine($"✅ Фото загружено: {apartment.ImagePath}");
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"❌ Файл не найден: {apartment.ImagePath}");
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"❌ Ошибка загрузки фото: {ex.Message}");
                            apartment.Image = null;
                        }
                    }
                    System.Diagnostics.Debug.WriteLine($"Квартира: {apartment.Title} | Путь: {apartment.ImagePath} | Фото есть: {apartment.Image != null}");
                    _apartments.Add(apartment);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных:\n{ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public IEnumerable<Apartment> GetAll() => _apartments.AsReadOnly();

        // Метод добавления квартиры (сохранение в БД)
        public void AddToDatabase(Apartment apartment)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                string query = @"INSERT INTO apartments 
                                (title, address, district, city, price, rooms, area, description, owner_name, owner_contact, housing_type, views, created_at) 
                                VALUES 
                                (@title, @address, @district, @city, @price, @rooms, @area, @desc, @owner, @contact, @type, 0, NOW())";

                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", apartment.Title);
                cmd.Parameters.AddWithValue("@address", apartment.Address);
                cmd.Parameters.AddWithValue("@district", apartment.District);
                cmd.Parameters.AddWithValue("@city", apartment.City);
                cmd.Parameters.AddWithValue("@price", apartment.Price);
                cmd.Parameters.AddWithValue("@rooms", apartment.Rooms);
                cmd.Parameters.AddWithValue("@area", apartment.Area);
                cmd.Parameters.AddWithValue("@desc", apartment.Description);
                cmd.Parameters.AddWithValue("@owner", apartment.OwnerName);
                cmd.Parameters.AddWithValue("@contact", apartment.OwnerContact);
                cmd.Parameters.AddWithValue("@type", apartment.HousingType);

                cmd.ExecuteNonQuery();

                // Обновляем список в памяти
                LoadFromDatabase();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        // Метод фильтрации (работает с загруженным списком)
        public IEnumerable<Apartment> GetFiltered(FilterCriteria criteria)
        {
            var query = _apartments.AsEnumerable();

            if (criteria.MinPrice.HasValue) query = query.Where(a => a.Price >= criteria.MinPrice.Value);
            if (criteria.MaxPrice.HasValue) query = query.Where(a => a.Price <= criteria.MaxPrice.Value);
            if (criteria.MinRooms.HasValue) query = query.Where(a => a.Rooms >= criteria.MinRooms.Value);
            if (criteria.MaxRooms.HasValue) query = query.Where(a => a.Rooms <= criteria.MaxRooms.Value);
            if (!string.IsNullOrWhiteSpace(criteria.District)) query = query.Where(a => a.District.Equals(criteria.District, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(criteria.HousingType)) query = query.Where(a => a.HousingType.Equals(criteria.HousingType, StringComparison.OrdinalIgnoreCase));

            query = criteria.SortBy switch
            {
                "PriceAsc" => query.OrderBy(a => a.Price),
                "PriceDesc" => query.OrderByDescending(a => a.Price),
                "Popular" => query.OrderByDescending(a => a.Views),
                _ => query.OrderByDescending(a => a.CreatedAt)
            };

            return query.ToList();
        }

        public Apartment? GetById(int id) => _apartments.FirstOrDefault(a => a.Id == id);

        public void IncrementViews(int id)
        {
            var apt = GetById(id);
            if (apt != null)
            {
                apt.Views++;
                // Тут можно добавить UPDATE запрос в БД, но для лабы хватит и в памяти
            }
        }

        public IEnumerable<string> GetDistricts() => _apartments.Select(a => a.District).Distinct().OrderBy(d => d);
        public IEnumerable<string> GetHousingTypes() => _apartments.Select(a => a.HousingType).Distinct();

        public bool DeleteApartment(int apartmentId, User currentUser)
        {
            try
            {
                var apartment = GetById(apartmentId);
                if (apartment == null) return false;

                // ПРОВЕРКА ПРАВ:
                // 1. Арендодатель может удалить ТОЛЬКО своё объявление.
                // 2. Админ может удалить ВСЁ.
                // 3. Арендатор не имеет кнопки удаления (логика в UI).
                if (currentUser.Role == UserRole.Landlord && apartment.OwnerId != currentUser.Id)
                {
                    MessageBox.Show("Вы можете удалять только свои объявления!", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                // Удаляем из базы
                string query = "DELETE FROM apartments WHERE id = @id";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", apartmentId);
                cmd.ExecuteNonQuery();

                // Логируем удаление для статистики
                string logQuery = "INSERT INTO logs (action_type, apartment_id) VALUES ('DELETED', @id)";
                using var logCmd = new MySqlCommand(logQuery, conn);
                logCmd.Parameters.AddWithValue("@id", apartmentId);
                logCmd.ExecuteNonQuery();

                // Обновляем список в памяти
                LoadFromDatabase();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка БД");
                return false;
            }
        }
    }
}