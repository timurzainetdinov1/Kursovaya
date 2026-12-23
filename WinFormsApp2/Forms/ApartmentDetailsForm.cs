using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp2.Controls;
using WinFormsApp2.Models;
using WinFormsApp2.Services;

namespace WinFormsApp2.Forms
{
    public class ApartmentDetailsForm : Form
    {
        private readonly Apartment _apartment;
        private readonly FavoritesService _favoritesService;
        private readonly ApartmentService _apartmentService; // Нужно для удаления
        private readonly User _currentUser; // Нужно для проверки прав
        private bool _isFavorite;

        // Добавили параметры: service и user
        public ApartmentDetailsForm(Apartment apartment, bool isFavorite, FavoritesService favoritesService, ApartmentService service, User user)
        {
            _apartment = apartment;
            _isFavorite = isFavorite;
            _favoritesService = favoritesService;
            _apartmentService = service;
            _currentUser = user;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = _apartment.Title;
            Size = new Size(750, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;
            Padding = new Padding(20);

            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(0)
            };

            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // 1. Фото
            var imgPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(245, 245, 245), Margin = new Padding(0, 0, 0, 15) };
            if (_apartment.Image != null)
                imgPanel.Controls.Add(new PictureBox { Dock = DockStyle.Fill, Image = _apartment.Image, SizeMode = PictureBoxSizeMode.StretchImage });
            else
                imgPanel.Controls.Add(new Label { Text = "📷 Нет фото", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 14), ForeColor = Color.Gray });
            mainPanel.Controls.Add(imgPanel, 0, 0);

            // 2. Заголовок
            var headerPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Margin = new Padding(0, 0, 0, 10) };
            var lblPrice = new Label { Text = $"{_apartment.Price:N0} ₽/мес", Font = new Font("Segoe UI Semibold", 22, FontStyle.Bold), ForeColor = Color.FromArgb(26, 115, 232), AutoSize = true };
            var lblTitle = new Label { Text = _apartment.Title, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(32, 33, 36), AutoSize = true, Margin = new Padding(15, 5, 0, 0) };
            headerPanel.Controls.AddRange(new Control[] { lblPrice, lblTitle });
            mainPanel.Controls.Add(headerPanel, 0, 1);

            // 3. Бейджи
            var infoPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Margin = new Padding(0, 0, 0, 15), WrapContents = true };
            infoPanel.Controls.Add(CreateBadge($"🏠 {_apartment.HousingType}"));
            infoPanel.Controls.Add(CreateBadge($"🛏 {_apartment.Rooms} комн."));
            infoPanel.Controls.Add(CreateBadge($"📏 {_apartment.Area} м²"));
            infoPanel.Controls.Add(CreateBadge($"📍 {_apartment.District}"));
            mainPanel.Controls.Add(infoPanel, 0, 2);

            // 4. Описание
            var descPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 5, 0, 15) };
            var lblDescTitle = new Label { Text = "Описание", Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true, Location = new Point(0, 0), ForeColor = Color.Gray };
            var lblDesc = new Label
            {
                Text = string.IsNullOrWhiteSpace(_apartment.Description) ? "Описание отсутствует" : _apartment.Description,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(60, 60, 60),
                AutoSize = false,
                Size = new Size(600, 80),
                Location = new Point(0, 25),
                MaximumSize = new Size(600, 100)
            };
            descPanel.Controls.AddRange(new Control[] { lblDescTitle, lblDesc });
            mainPanel.Controls.Add(descPanel, 0, 3);

            // 5. Контакты
            var contactPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 250, 250), Height = 70, Padding = new Padding(15) };
            var lblContactTitle = new Label { Text = "📞 Контакты владельца", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(15, 10), AutoSize = true };
            var lblOwner = new Label { Text = _apartment.OwnerName, Font = new Font("Segoe UI", 11), Location = new Point(15, 30), AutoSize = true };
            var lblPhone = new Label { Text = _apartment.OwnerContact, Font = new Font("Segoe UI", 11), ForeColor = Color.FromArgb(26, 115, 232), Location = new Point(150, 30), AutoSize = true };
            contactPanel.Controls.AddRange(new Control[] { lblContactTitle, lblOwner, lblPhone });
            mainPanel.Controls.Add(contactPanel, 0, 4);

            // 6. Кнопки (Добавляем кнопку Удалить)
            var actionsPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Padding = new Padding(0, 10, 0, 0), Height = 50 };

            var btnFavorite = new Button { Text = _isFavorite ? "❤️ В избранном" : "🤍 В избранное", Size = new Size(160, 40), Margin = new Padding(0, 0, 10, 0), Cursor = Cursors.Hand, Font = new Font("Segoe UI", 10), BackColor = _isFavorite ? Color.FromArgb(232, 26, 74) : Color.White, ForeColor = _isFavorite ? Color.White : Color.FromArgb(32, 33, 36), FlatStyle = FlatStyle.Flat };
            btnFavorite.FlatAppearance.BorderSize = 1;
            btnFavorite.Click += BtnFavorite_Click;

            // КНОПКА УДАЛИТЬ
            var btnDelete = new Button { Text = "🗑 Удалить", Size = new Size(160, 40), Margin = new Padding(0, 0, 10, 0), Cursor = Cursors.Hand, Font = new Font("Segoe UI", 10), BackColor = Color.White, ForeColor = Color.Red, FlatStyle = FlatStyle.Flat };
            btnDelete.FlatAppearance.BorderSize = 1;
            btnDelete.Click += BtnDelete_Click;

            // ЛОГИКА ВИДИМОСТИ КНОПКИ
            if (_currentUser.Role == UserRole.Tenant)
            {
                btnDelete.Visible = false; // Арендатор не видит кнопку
            }
            else if (_currentUser.Role == UserRole.Landlord)
            {
                // Арендодатель видит кнопку, только если это ЕГО квартира
                if (_apartment.OwnerId != _currentUser.Id)
                    btnDelete.Visible = false;
            }
            // Админ видит кнопку всегда

            var btnClose = new Button { Text = "Закрыть", Size = new Size(120, 40), Cursor = Cursors.Hand, Font = new Font("Segoe UI", 10), BackColor = Color.FromArgb(240, 240, 240), FlatStyle = FlatStyle.Flat };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();

            actionsPanel.Controls.AddRange(new Control[] { btnFavorite, btnDelete, btnClose });
            mainPanel.Controls.Add(actionsPanel, 0, 5);

            Controls.Add(mainPanel);
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите удалить это объявление? Это действие нельзя отменить.", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                if (_apartmentService.DeleteApartment(_apartment.Id, _currentUser))
                {
                    ToastNotification.Show("Объявление удалено", ToastType.Success, this);
                    this.Close(); // Закрываем окно деталей
                }
            }
        }

        private void BtnFavorite_Click(object? sender, EventArgs e)
        {
            if (_isFavorite) { _favoritesService.Remove(_apartment.Id); ToastNotification.Show("Удалено из избранного", ToastType.Info, this); }
            else { _favoritesService.Add(_apartment.Id); ToastNotification.Show("Добавлено в избранное", ToastType.Success, this); }
            _isFavorite = !_isFavorite;
        }

        private Panel CreateBadge(string text) => new()
        {
            Text = text,
            AutoSize = true,
            BackColor = Color.FromArgb(240, 247, 255),
            Margin = new Padding(0, 0, 8, 0),
            Font = new Font("Segoe UI", 9),
            Padding = new Padding(10, 5, 10, 5)
        };
    }
}