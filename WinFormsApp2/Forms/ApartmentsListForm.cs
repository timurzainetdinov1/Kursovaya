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
    public class ApartmentsListForm : UserControl
    {
        private readonly User _currentUser;
        private readonly ApartmentService _apartmentService;
        private readonly FavoritesService _favoritesService;
        private FlowLayoutPanel _flowPanel = null!;
        private ComboBox _cmbSort = null!, _cmbDistrict = null!, _cmbHousingType = null!;
        private TextBox _txtMinPrice = null!, _txtMaxPrice = null!, _txtMinRooms = null!, _txtMaxRooms = null!;

        public ApartmentsListForm(ApartmentService apartmentService, FavoritesService favoritesService, User user)
        {
            _apartmentService = apartmentService;
            _favoritesService = favoritesService;
            _currentUser = user; // Добавили эту строку
            InitializeComponent();
            LoadFilters();
            ApplyFilters();
        }

        private void InitializeComponent()
        {
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 250, 250);
            Padding = new Padding(0);

            // Заголовок
            var lblTitle = new Label
            {
                Text = "📋 Все квартиры",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(32, 33, 36),
                AutoSize = true,
                Location = new Point(20, 10)
            };

            // Панель фильтров
            var filterGroupBox = new GroupBox
            {
                Text = "🔍 Фильтры",
                Location = new Point(20, 45),
                Size = new Size(1000, 120),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White
            };

            // Элементы фильтров
            var lblMinPrice = new Label { Text = "Мин. цена:", Location = new Point(20, 20), AutoSize = true };
            _txtMinPrice = new TextBox { Location = new Point(20, 42), Size = new Size(140, 30), Font = new Font("Segoe UI", 9) };

            var lblMaxPrice = new Label { Text = "Макс. цена:", Location = new Point(200, 20), AutoSize = true };
            _txtMaxPrice = new TextBox { Location = new Point(200, 42), Size = new Size(140, 30), Font = new Font("Segoe UI", 9) };

            var lblMinRooms = new Label { Text = "Комнат от:", Location = new Point(380, 20), AutoSize = true };
            _txtMinRooms = new TextBox { Location = new Point(380, 42), Size = new Size(80, 30), Font = new Font("Segoe UI", 9) };

            var lblMaxRooms = new Label { Text = "до:", Location = new Point(480, 20), AutoSize = true };
            _txtMaxRooms = new TextBox { Location = new Point(480, 42), Size = new Size(80, 30), Font = new Font("Segoe UI", 9) };

            var lblDistrict = new Label { Text = "Район:", Location = new Point(20, 75), AutoSize = true };
            _cmbDistrict = new ComboBox { Location = new Point(20, 95), Size = new Size(180, 30), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblHousingType = new Label { Text = "Тип жилья:", Location = new Point(240, 75), AutoSize = true };
            _cmbHousingType = new ComboBox { Location = new Point(240, 95), Size = new Size(180, 30), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblSort = new Label { Text = "Сортировка:", Location = new Point(460, 75), AutoSize = true };
            _cmbSort = new ComboBox { Location = new Point(460, 95), Size = new Size(180, 30), DropDownStyle = ComboBoxStyle.DropDownList };

            var btnApply = new Button { Text = "Применить", Location = new Point(850, 75), Size = new Size(130, 35), BackColor = Color.FromArgb(26, 115, 232), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnApply.FlatAppearance.BorderSize = 0;
            btnApply.Click += (s, e) => ApplyFilters();

            filterGroupBox.Controls.AddRange(new Control[] {
                lblMinPrice, _txtMinPrice,
                lblMaxPrice, _txtMaxPrice,
                lblMinRooms, _txtMinRooms,
                lblMaxRooms, _txtMaxRooms,
                lblDistrict, _cmbDistrict,
                lblHousingType, _cmbHousingType,
                lblSort, _cmbSort,
                btnApply
            });

            // Создаем topPanel и добавляем в него элементы
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 180,
                BackColor = Color.White
            };
            topPanel.Controls.AddRange(new Control[] { lblTitle, filterGroupBox });

            // Панель карточек
            _flowPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(20, 15, 20, 20)
            };

            // Добавляем контролы: сначала карточки (вниз), потом верхнюю панель (вверх)
            Controls.Add(_flowPanel);
            Controls.Add(topPanel);

            LoadFilters();
            ApplyFilters();
        }

        private void LoadFilters()
        {
            _cmbSort.Items.AddRange(new[] { "Новые объявления", "Дешевле сначала", "Дороже сначала", "Популярные" });
            _cmbSort.SelectedIndex = 0;

            _cmbDistrict.Items.Add("Все районы");
            _cmbDistrict.Items.AddRange(_apartmentService.GetDistricts().ToArray());
            _cmbDistrict.SelectedIndex = 0;

            _cmbHousingType.Items.Add("Все типы");
            _cmbHousingType.Items.AddRange(_apartmentService.GetHousingTypes().ToArray());
            _cmbHousingType.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            _flowPanel.Controls.Clear();

            var criteria = new FilterCriteria
            {
                MinPrice = decimal.TryParse(_txtMinPrice.Text, out var minP) ? minP : null,
                MaxPrice = decimal.TryParse(_txtMaxPrice.Text, out var maxP) ? maxP : null,
                MinRooms = int.TryParse(_txtMinRooms.Text, out var minR) ? minR : null,
                MaxRooms = int.TryParse(_txtMaxRooms.Text, out var maxR) ? maxR : null,
                District = _cmbDistrict.SelectedIndex > 0 ? _cmbDistrict.SelectedItem?.ToString() : null,
                HousingType = _cmbHousingType.SelectedIndex > 0 ? _cmbHousingType.SelectedItem?.ToString() : null,
                SortBy = _cmbSort.SelectedIndex switch { 1 => "PriceAsc", 2 => "PriceDesc", 3 => "Popular", _ => "Newest" }
            };

            var apartments = _apartmentService.GetFiltered(criteria).ToList();

            if (apartments.Count == 0)
            {
                _flowPanel.Controls.Add(new Label { Text = "❌ Квартиры не найдены", Font = new Font("Segoe UI", 14), ForeColor = Color.Gray, AutoSize = true, Padding = new Padding(50) });
                return;
            }

            foreach (var apt in apartments)
            {
                var card = new ApartmentCard(apt, _favoritesService.IsFavorite(apt.Id), ShowDetails, ToggleFavorite);
                _flowPanel.Controls.Add(card);
            }
        }

        private void ShowDetails(Apartment apt)
        {
            _apartmentService.IncrementViews(apt.Id);
            var detailsForm = new ApartmentDetailsForm(apt, _favoritesService.IsFavorite(apt.Id), _favoritesService, _apartmentService, _currentUser);
            detailsForm.ShowDialog();
        }
        private void ToggleFavorite(Apartment apt)
        {
            if (_favoritesService.IsFavorite(apt.Id)) { _favoritesService.Remove(apt.Id); ToastNotification.Show("Удалено из избранного", ToastType.Info, this.FindForm()); }
            else { _favoritesService.Add(apt.Id); ToastNotification.Show("Добавлено в избранное", ToastType.Success, this.FindForm()); }
            ApplyFilters();
        }
    }
}