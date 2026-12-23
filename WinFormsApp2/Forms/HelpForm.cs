using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2.Forms
{
    public class HelpForm : Form
    {
        public HelpForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = " Руководство пользователя - Premium Rent";
            Size = new Size(650, 550);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;
            Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "📖 Руководство пользователя",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 115, 232),
                AutoSize = true,
                Location = new Point(0, 0)
            };

            var tabs = new TabControl
            {
                Location = new Point(0, 50),
                Size = new Size(610, 420),
                Font = new Font("Segoe UI", 10)
            };

            // Вкладка 1: Начало работы
            var tabStart = new TabPage("🚀 Начало");
            tabStart.Padding = new Padding(10);
            var txtStart = CreateTextBlock(
                "1️ При запуске выберите режим входа:\n\n" +
                "• 👤 «Я ищу квартиру» — вход без пароля (только просмотр)\n" +
                "• 🔑 «Вход для Администратора» — введите логин/пароль (admin / 123)\n\n" +
                "2️⃣ После входа вы попадете на главную страницу с популярными объявлениями.\n\n" +
                "3️⃣ Используйте меню слева для навигации по разделам.",
                Color.FromArgb(240, 247, 255));
            tabStart.Controls.Add(txtStart);

            // Вкладка 2: Поиск квартир
            var tabSearch = new TabPage("🔍 Поиск");
            tabSearch.Padding = new Padding(10);
            var txtSearch = CreateTextBlock(
                "📋 Раздел «Список квартир»\n\n" +
                "• Используйте фильтры: цена, количество комнат, район, тип жилья\n" +
                "• Настройте сортировку (по цене, популярности, дате)\n" +
                "• Нажмите «Применить» для обновления списка\n\n" +
                " Карточки отображаются по 3 в ряд.\n" +
                " Нажмите «Подробнее» на карточке, чтобы увидеть детали.",
                Color.FromArgb(255, 248, 225));
            tabSearch.Controls.Add(txtSearch);

            // Вкладка 3: Добавление
            var tabAdd = new TabPage("➕ Добавление");
            tabAdd.Padding = new Padding(10);
            var txtAdd = CreateTextBlock(
                "⚠️ Доступно только для Арендодателей и Администраторов\n\n" +
                "1️ Нажмите «Добавить» в меню слева\n" +
                "2️⃣ Заполните все обязательные поля (отмечены *)\n" +
                "3️⃣ Нажмите «Загрузить фото» для выбора изображения\n" +
                "4️⃣ Нажмите «Опубликовать» для сохранения\n\n" +
                " Фото сохраняется в папку Images проекта.",
                Color.FromArgb(232, 245, 233));
            tabAdd.Controls.Add(txtAdd);

            // Вкладка 4: Избранное
            var tabFav = new TabPage("❤️ Избранное");
            tabFav.Padding = new Padding(10);
            var txtFav = CreateTextBlock(
                "• На главной или в списке нажмите иконку 🤍 на карточке\n" +
                "• Квартира добавится в раздел «Избранное»\n" +
                "• Для удаления нажмите ❤️ повторно\n\n" +
                "✨ Избранное сохраняется после перезапуска программы!",
                Color.FromArgb(252, 228, 236));
            tabFav.Controls.Add(txtFav);

            // Вкладка 5: Роли
            var tabRoles = new TabPage("👥 Роли");
            tabRoles.Padding = new Padding(10);
            var txtRoles = CreateTextBlock(
                "🔹 Гость (Tenant): Просмотр, избранное\n" +
                "🔹 Арендодатель (Landlord): Всё + добавление и удаление своих объявлений\n" +
                "🔹 Администратор (Admin): Полный доступ + статистика\n\n" +
                "Данные для входа:\n" +
                "• admin / 123 (Админ)\n" +
                "• owner / 123 (Арендодатель)\n" +
                "• user / 123 (Пользователь)",
                Color.FromArgb(243, 229, 245));
            tabRoles.Controls.Add(txtRoles);

            tabs.TabPages.AddRange(new TabPage[] { tabStart, tabSearch, tabAdd, tabFav, tabRoles });

            var btnClose = new Button
            {
                Text = "Закрыть",
                Location = new Point(250, 470),  // Было 480, сделал 470 (выше)
                Size = new Size(150, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(26, 115, 232),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { lblTitle, tabs, btnClose });
        }

        private TextBox CreateTextBlock(string text, Color bgColor)
        {
            return new TextBox
            {
                Text = text,
                ReadOnly = true,
                Multiline = true,
                WordWrap = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(32, 33, 36),
                BackColor = bgColor,
                BorderStyle = BorderStyle.None,
                Location = new Point(10, 10),
                Size = new Size(570, 350),
                Padding = new Padding(15)
            };
        }
    }
}