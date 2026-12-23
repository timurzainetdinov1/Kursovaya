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
    public class HomeForm : UserControl
    {
        private readonly ApartmentService _apartmentService;
        private readonly FavoritesService _favoritesService;
        private readonly User _currentUser; // Добавили поле для текущего пользователя

        // Добавили параметр User в конструктор
        public HomeForm(ApartmentService aptService, FavoritesService favService, User user)
        {
            _apartmentService = aptService;
            _favoritesService = favService;
            _currentUser = user; // Сохраняем пользователя
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 250, 250);
            Padding = new Padding(20);

            var lblPopular = new Label
            {
                Text = "🔥 Популярные объявления",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(32, 33, 36),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            var cardsPanel = new FlowLayoutPanel
            {
                Location = new Point(20, 70),
                Size = new Size(1020, 950),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0)
            };

            var expensiveApartments = _apartmentService.GetAll()
                .OrderByDescending(a => a.Price)
                .Take(6)
                .ToList();

            foreach (var apt in expensiveApartments)
            {
                cardsPanel.Controls.Add(new ApartmentCard(apt, _favoritesService.IsFavorite(apt.Id), ShowDetails, ToggleFavorite));
            }

            Controls.AddRange(new Control[] { lblPopular, cardsPanel });
        }

        private void ShowDetails(Apartment apt)
        {
            _apartmentService.IncrementViews(apt.Id);
            var detailsForm = new ApartmentDetailsForm(apt, _favoritesService.IsFavorite(apt.Id), _favoritesService, _apartmentService, _currentUser);
            detailsForm.ShowDialog();
        }

        private void ToggleFavorite(Apartment apt)
        {
            if (_favoritesService.IsFavorite(apt.Id))
            {
                _favoritesService.Remove(apt.Id);
                ToastNotification.Show("Удалено из избранного", ToastType.Info, FindForm());
            }
            else
            {
                _favoritesService.Add(apt.Id);
                ToastNotification.Show("Добавлено в избранное", ToastType.Success, FindForm());
            }
        }
    }
}