using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp2.Controls;
using WinFormsApp2.Services;
using WinFormsApp2.Utils;
using WinFormsApp2.Forms;
using WinFormsApp2.Models;
namespace WinFormsApp2.Forms
{
    public class ProfileForm : UserControl
    {
        private readonly UserService _userService;
        private readonly User _currentUser;
        private TextBox _txtName = null!;
        private TextBox _txtEmail = null!;
        private TextBox _txtPhone = null!;

        public ProfileForm(UserService userService, User currentUser)
        {
            _userService = userService;
            _currentUser = currentUser;
            InitializeComponent();
            LoadUserData();
        }

        private void InitializeComponent()
        {
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 250, 250);
            Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "👤 Профиль пользователя",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(32, 33, 36),
                AutoSize = true,
                Location = new Point(0, 0)
            };

            var panel = new FlowLayoutPanel
            {
                Location = new Point(0, 60),
                AutoSize = true,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(20)
            };

            // Аватар
            var avatarPanel = new Panel { Size = new Size(120, 120), BackColor = Color.FromArgb(26, 115, 232), Margin = new Padding(0, 0, 0, 20) };
            var lblAvatar = new Label
            {
                Text = _currentUser.Username.Substring(0, 1).ToUpper(),
                Font = new Font("Segoe UI", 48, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            avatarPanel.Controls.Add(lblAvatar);
            panel.Controls.Add(avatarPanel);

            // Поля
            _txtName = CreateField("Имя:", panel);
            _txtEmail = CreateField("Email:", panel);
            _txtPhone = CreateField("Телефон:", panel);

            // Роль (только для чтения)
            var lblRole = new Label { Text = "Роль:", Font = new Font("Segoe UI", 10), AutoSize = true, Margin = new Padding(0, 10, 0, 5) };
            var txtRole = new TextBox { Size = new Size(350, 35), Font = new Font("Segoe UI", 11), Margin = new Padding(0, 0, 0, 15), ReadOnly = true, BackColor = Color.FromArgb(240, 240, 240) };
            txtRole.Text = _currentUser.Role.ToString();
            panel.Controls.Add(lblRole);
            panel.Controls.Add(txtRole);

            // Кнопка
            var btnSave = new Button
            {
                Text = "💾 Сохранить изменения",
                Size = new Size(250, 45),
                Margin = new Padding(0, 20, 0, 0),
                BackColor = Color.FromArgb(26, 115, 232),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            panel.Controls.Add(btnSave);

            Controls.AddRange(new Control[] { lblTitle, panel });
        }

        private TextBox CreateField(string label, FlowLayoutPanel panel)
        {
            var lbl = new Label { Text = label, Font = new Font("Segoe UI", 10), AutoSize = true, Margin = new Padding(0, 10, 0, 5) };
            var txt = new TextBox { Size = new Size(350, 35), Font = new Font("Segoe UI", 11), Margin = new Padding(0, 0, 0, 15) };
            panel.Controls.Add(lbl);
            panel.Controls.Add(txt);
            return txt;
        }

        private void LoadUserData()
        {
            _txtName.Text = _currentUser.Name;
            _txtEmail.Text = _currentUser.Email;
            _txtPhone.Text = _currentUser.Phone;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("Имя обязательно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentUser.Name = _txtName.Text.Trim();
            _currentUser.Email = _txtEmail.Text.Trim();
            _currentUser.Phone = _txtPhone.Text.Trim();

            MessageBox.Show("✅ Профиль обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}