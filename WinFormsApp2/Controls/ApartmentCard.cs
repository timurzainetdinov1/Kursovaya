using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp2.Models;

namespace WinFormsApp2.Controls
{
    public class ApartmentCard : Panel
    {
        public ApartmentCard(Apartment apt, bool isFav, Action<Apartment> onDetails, Action<Apartment> onFav)
        {
            // Увеличили высоту карточки до 430, чтобы влезли новые отступы
            Size = new Size(300, 430);
            BackColor = Color.White;
            Margin = new Padding(10);
            Cursor = Cursors.Hand;
            BorderStyle = BorderStyle.FixedSingle;

            // 1. Картинка (высота 170)
            var imgPanel = new Panel { Location = new Point(0, 0), Size = new Size(300, 170), BackColor = Color.FromArgb(240, 240, 240) };
            if (apt.Image != null)
            {
                var pic = new PictureBox { Dock = DockStyle.Fill, Image = apt.Image, SizeMode = PictureBoxSizeMode.StretchImage };
                imgPanel.Controls.Add(pic);
            }
            else
            {
                imgPanel.Controls.Add(new Label { Text = "📷 Нет фото", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12), ForeColor = Color.Gray });
            }

            var btnFav = new Button { Text = isFav ? "❤️" : "🤍", Size = new Size(36, 36), Location = new Point(250, 10), FlatStyle = FlatStyle.Flat, BackColor = Color.White, Font = new Font("Segoe UI", 14) };
            btnFav.FlatAppearance.BorderSize = 0;
            btnFav.Click += (s, e) => onFav(apt);
            imgPanel.Controls.Add(btnFav);

            Controls.Add(imgPanel);

            // 2. Текст (увеличили отступы)

            // Цена (Y=185) - отступ от картинки 15px
            var lblPrice = new Label
            {
                Text = $"{apt.Price:N0} ₽/мес",
                Location = new Point(15, 185),
                Font = new Font("Segoe UI Semibold", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 115, 232),
                AutoSize = true
            };
            Controls.Add(lblPrice);

            // Название (Y=215) - отступ от цены 30px (чтобы не накладывалось)
            var lblTitle = new Label
            {
                Text = apt.Title,
                Location = new Point(15, 215),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(32, 33, 36),
                Size = new Size(270, 30)
            };
            Controls.Add(lblTitle);

            // Описание (Y=255) - отступ от названия 40px
            string desc = string.IsNullOrWhiteSpace(apt.Description) ? "Описание отсутствует" : apt.Description;
            if (desc.Length > 75) desc = desc.Substring(0, 75) + "...";

            var lblDesc = new Label
            {
                Text = desc,
                Location = new Point(15, 255),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Size = new Size(270, 45)
            };
            Controls.Add(lblDesc);

            // Характеристики (Y=310) - отступ от описания 55px
            var lblInfo = new Label
            {
                Text = $"{apt.Rooms} комн. • {apt.Area} м² • {apt.HousingType}",
                Location = new Point(15, 310),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.DimGray,
                AutoSize = true
            };
            Controls.Add(lblInfo);

            // 3. Кнопка (Y=365) - отступ от характеристик 55px
            var btnDetails = new Button
            {
                Text = "Подробнее →",
                Location = new Point(15, 365),
                Size = new Size(270, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(26, 115, 232),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnDetails.FlatAppearance.BorderSize = 0;
            btnDetails.Click += (s, e) => onDetails(apt);
            Controls.Add(btnDetails);
        }
    }
}