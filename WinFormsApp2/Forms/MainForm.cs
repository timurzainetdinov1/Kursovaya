using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp2.Models;
using WinFormsApp2.Services;

namespace WinFormsApp2.Forms
{
    public class MainForm : Form
    {
        private User _currentUser = null!;
        private readonly ApartmentService _apartmentService;
        private readonly FavoritesService _favoritesService;
        private readonly UserService _userService;
        private Panel _contentPanel = null!;
        private Panel _sidebar = null!;
        private Button _btnHome = null!, _btnList = null!, _btnAdd = null!, _btnFavorites = null!, _btnProfile = null!;
        private Button _btnAdminPanel = null!;

        public MainForm(User user)
        {
            _currentUser = user;
            _apartmentService = new ApartmentService();
            _favoritesService = new FavoritesService();
            _userService = new UserService();

            InitializeComponent();
            ShowHome();
            ApplyRolePermissions();
        }

        private void InitializeComponent()
        {
            Text = $"Premium Rent - {_currentUser.Username}";
            Size = new Size(1100, 650);  // Уменьшил размер окна
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 550);
            BackColor = Color.FromArgb(250, 250, 250);

            
            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 200,  // Было 250
                BackColor = Color.White,
                Padding = new Padding(0)
            };

            
            var logoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,  // Было 100
                BackColor = Color.White,
                Padding = new Padding(15, 15, 15, 15)
            };

            var lblLogo = new Label
            {
                Text = "🏠 Premium Rent",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),  // Было 18
                ForeColor = Color.FromArgb(26, 115, 232),
                AutoSize = true,
                Location = new Point(15, 20)
            };
            logoPanel.Controls.Add(lblLogo);

            var navPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(5, 15, 5, 0),  // Уменьшил отступы
                AutoSize = true,
                BackColor = Color.White,
                WrapContents = false
            };

            _btnHome = CreateNavButton("🏠 Главная", ShowHome);
            _btnList = CreateNavButton("📋 Список", ShowApartmentsList);
            _btnAdd = CreateNavButton("➕ Добавить", ShowAddApartment);
            _btnFavorites = CreateNavButton("❤️ Избранное", ShowFavorites);
            _btnAdminPanel = CreateNavButton("📊 Статистика", ShowAdminStats);
            _btnAdminPanel.Visible = false;

            navPanel.Controls.AddRange(new Control[] {
                _btnHome, _btnList, _btnAdd, _btnFavorites, _btnAdminPanel
            });

            _sidebar.Controls.Add(navPanel);
            _sidebar.Controls.Add(logoPanel);

            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 20, 20, 20),  // Было 40, 30, 40, 30
                BackColor = Color.FromArgb(250, 250, 250),
                AutoScroll = true
            };

            Controls.Add(_contentPanel);
            Controls.Add(_sidebar);

            _sidebar.SendToBack();
            _contentPanel.BringToFront();
            Controls.Add(_contentPanel);
            Controls.Add(_sidebar);

            _sidebar.SendToBack();
            _contentPanel.BringToFront();

            var btnHelp = new Button
            {
                Text = "❓ Помощь",
                Size = new Size(120, 35),
                Location = new Point(this.ClientSize.Width - 280, 10),  
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(26, 115, 232),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnHelp.FlatAppearance.BorderSize = 0;
            btnHelp.Click += (s, e) => new HelpForm().ShowDialog();

            Controls.Add(btnHelp);
            btnHelp.BringToFront();
            

        }
        


        private void ApplyRolePermissions()
        {
            switch (_currentUser.Role)
            {
                case UserRole.Tenant:
                    _btnAdd.Visible = false;
                    _btnAdminPanel.Visible = false;
                    break;

                case UserRole.Landlord:
                    _btnAdd.Visible = true;
                    _btnAdminPanel.Visible = false;
                    break;

                case UserRole.Admin:
                    _btnAdd.Visible = true;
                    _btnAdminPanel.Visible = true;
                    break;
            }
        }

        private Button CreateNavButton(string text, Action onClick)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(180, 40),  // Было 230, 50
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(95, 99, 104),
                Font = new Font("Segoe UI", 9, FontStyle.Regular),  // Было 11
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 5), 
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private void ClearContent() => _contentPanel.Controls.Clear();

        private void ShowHome() { Navigate(new HomeForm(_apartmentService, _favoritesService, _currentUser), _btnHome); }
        private void ShowApartmentsList() { Navigate(new ApartmentsListForm(_apartmentService, _favoritesService, _currentUser), _btnList); }
        private void ShowAddApartment() { Navigate(new AddApartmentForm(_apartmentService, _currentUser), _btnAdd); }
        private void ShowFavorites() { Navigate(new FavoritesForm(_apartmentService, _favoritesService, _currentUser), _btnFavorites); }
        private void ShowProfile() { Navigate(new ProfileForm(_userService, _currentUser), _btnProfile); }
        private void ShowAdminStats() { Navigate(new AdminStatsForm(), _btnAdminPanel); }

        private void Navigate(UserControl form, Button activeBtn)
        {
            ClearContent();
            form.Dock = DockStyle.Fill; 
            form.Padding = new Padding(0);
            form.BackColor = Color.FromArgb(250, 250, 250);
            form.Location = new Point(0, 0);
            _contentPanel.Controls.Add(form);

            foreach (var btn in new[] { _btnHome, _btnList, _btnAdd, _btnFavorites, _btnAdminPanel })
            {
                if (btn == activeBtn)
                {
                    btn.BackColor = Color.FromArgb(240, 247, 255);
                    btn.ForeColor = Color.FromArgb(26, 115, 232);
                }
                else
                {
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Color.FromArgb(95, 99, 104);
                }
            }
        }
    }
}