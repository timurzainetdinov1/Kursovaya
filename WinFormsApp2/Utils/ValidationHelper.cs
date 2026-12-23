using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WinFormsApp2.Utils
{
    public static class ValidationHelper
    {
        public static bool ValidateRequired(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                MessageBox.Show($"Поле \"{fieldName}\" обязательно для заполнения", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        public static bool ValidatePositiveNumber(string value, string fieldName, out int result)
        {
            result = 0;
            if (!int.TryParse(value, out result) || result <= 0)
            {
                MessageBox.Show($"Поле \"{fieldName}\" должно быть положительным числом", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        public static bool ValidatePositiveNumber(string value, string fieldName, out double result)
        {
            result = 0;
            if (!double.TryParse(value, out result) || result <= 0)
            {
                MessageBox.Show($"Поле \"{fieldName}\" должно быть положительным числом", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        public static bool ValidatePositiveNumber(string value, string fieldName, out decimal result)
        {
            result = 0;
            if (!decimal.TryParse(value, out result) || result <= 0)
            {
                MessageBox.Show($"Поле \"{fieldName}\" должно быть положительным числом", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        public static bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Email обязателен для заполнения", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, pattern))
            {
                MessageBox.Show("Введите корректный email адрес", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}