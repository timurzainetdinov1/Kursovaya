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
    public class FavoritesForm : UserControl
    {
        private readonly User _currentUser;
        private readonly ApartmentService _apartmentService;
        private readonly FavoritesService _favoritesService;


        public FavoritesForm(ApartmentService apartmentService, FavoritesService favoritesService, User user)
        {
            _apartmentService = apartmentService;
            _favoritesService = favoritesService;
            _currentUser = user; 
            InitializeComponent();
            LoadFavorites();
        }

        private void InitializeComponent()
        {
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 250, 250);
            var lblTitle = new Label { Text = "❤️ Избранное", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(32, 33, 36), AutoSize = true, Location = new Point(0, 0) };
            var flowPanel = new FlowLayoutPanel { Location = new Point(0, 50), AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = true };
            Controls.AddRange(new Control[] { lblTitle, flowPanel });
        }

        private void LoadFavorites()
        {
            var flowPanel = (FlowLayoutPanel)Controls[1];
            flowPanel.Controls.Clear();
            var favoriteIds = _favoritesService.GetFavoriteIds().ToList();

            if (favoriteIds.Count == 0)
                flowPanel.Controls.Add(new Label { Text = "💔 В избранном пока пусто\n\nДобавляйте понравившиеся квартиры, нажимая на сердечко ❤️", Font = new Font("Segoe UI", 14), ForeColor = Color.Gray, AutoSize = true, TextAlign = ContentAlignment.MiddleCenter });
            else
            {
                var apartments = _apartmentService.GetAll().Where(a => favoriteIds.Contains(a.Id)).ToList();
                foreach (var apt in apartments)
                    flowPanel.Controls.Add(new ApartmentCard(apt, true, ShowDetails, ToggleFavorite));
            }
        }

        private void ShowDetails(Apartment apt)
        {
            _apartmentService.IncrementViews(apt.Id);
            var detailsForm = new ApartmentDetailsForm(apt, _favoritesService.IsFavorite(apt.Id), _favoritesService, _apartmentService, _currentUser);
            detailsForm.ShowDialog();
        }
        private void ToggleFavorite(Apartment apt) { _favoritesService.Remove(apt.Id); ToastNotification.Show("Удалено из избранного", ToastType.Info, this.FindForm()); LoadFavorites(); }
    }
}