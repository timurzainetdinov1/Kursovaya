using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp2.Services;

namespace WinFormsApp2.Forms
{
    public class AdminStatsForm : UserControl
    {
        public AdminStatsForm()
        {
            InitializeComponent();
            UpdateStats();
        }

        private void InitializeComponent()
        {
            BackColor = Color.FromArgb(250, 250, 250);
            AutoScroll = true;

            var lblTitle = new Label
            {
                Text = "📊 Статистика",  // Укоротил
                Font = new Font("Segoe UI", 16, FontStyle.Bold),  // Было 24
                AutoSize = true,
                Location = new Point(10, 10)
            };

            var statsPanel = new TableLayoutPanel
            {
                Location = new Point(10, 50),  // Ближе к заголовку
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(10)  // Уменьшил отступы
            };

            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));  // Было 250
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));

            int row = 0;
            AddStatRow(statsPanel, row++, "Всего квартир:", "lblTotal", new Font("Segoe UI", 10));
            AddStatRow(statsPanel, row++, "Новых за сегодня:", "lblNew", new Font("Segoe UI", 10));
            AddStatRow(statsPanel, row++, "Пользователей:", "lblUsers", new Font("Segoe UI", 10));
            AddStatRow(statsPanel, row++, "В избранном:", "lblFavs", new Font("Segoe UI", 10));

            Controls.AddRange(new Control[] { lblTitle, statsPanel });
        }

        private void AddStatRow(TableLayoutPanel panel, int row, string labelText, string labelName, Font font)
        {
            var lbl = new Label { Text = labelText, Font = new Font("Segoe UI", 9), AutoSize = true };
            var val = new Label { Name = labelName, Text = "Загрузка...", Font = font, ForeColor = Color.FromArgb(26, 115, 232), AutoSize = true };

            panel.Controls.Add(lbl, 0, row);
            panel.Controls.Add(val, 1, row);
        }

        private void UpdateStats()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                var cmd1 = new MySqlCommand("SELECT COUNT(*) FROM apartments", conn);
                var total = cmd1.ExecuteScalar();

                var cmd2 = new MySqlCommand("SELECT COUNT(*) FROM apartments WHERE created_at > NOW() - INTERVAL 1 DAY", conn);
                var newToday = cmd2.ExecuteScalar();

                var cmd3 = new MySqlCommand("SELECT COUNT(*) FROM users", conn);
                var totalUsers = cmd3.ExecuteScalar();

                var cmd4 = new MySqlCommand("SELECT COUNT(*) FROM favorites WHERE user_id = 1", conn);
                var favCount = cmd4.ExecuteScalar();

                var lblTotal = (Label?)Controls.Find("lblTotal", true)[0];
                var lblNew = (Label?)Controls.Find("lblNew", true)[0];
                var lblUsers = (Label?)Controls.Find("lblUsers", true)[0];
                var lblFavs = (Label?)Controls.Find("lblFavs", true)[0];

                if (lblTotal != null) lblTotal.Text = $"{total}";
                if (lblNew != null) lblNew.Text = $"{newToday}";
                if (lblUsers != null) lblUsers.Text = $"{totalUsers}";
                if (lblFavs != null) lblFavs.Text = $"{favCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}