using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp2.Forms;
using WinFormsApp2.Models;
using WinFormsApp2.Services;

namespace WinFormsApp2
{
    public class AuthForm : Form
    {
        private UserService _userService = null!;
        private ComboBox _cmbMode = null!;
        private TextBox _txtUser = null!, _txtPass = null!;
        private Button _btnLogin = null!;
        private Panel _panelAdminInputs = null!; // Панель для полей админа

        public AuthForm()
        {
            _userService = new UserService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Вход в систему Premium Rent";
            Size = new Size(380, 380);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            // Заголовок
            var lblTitle = new Label
            {
                Text = "🏠 Premium Rent",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(110, 30),
                ForeColor = Color.FromArgb(26, 115, 232)
            };

            // Выбор режима (Комбобокс)
            _cmbMode = new ComboBox
            {
                Location = new Point(40, 80),
                Size = new Size(280, 35),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbMode.Items.Add("👤 Я ищу квартиру (Вход без пароля)");
            _cmbMode.Items.Add("🔑 Вход для Администратора");
            _cmbMode.SelectedIndex = 0;
            _cmbMode.SelectedIndexChanged += CmbMode_SelectedIndexChanged;

            // Панель для ввода данных Админа (изначально скрыта)
            _panelAdminInputs = new Panel
            {
                Location = new Point(40, 130),
                Size = new Size(280, 100),
                Visible = false // Скрыто по умолчанию
            };

            var lblUser = new Label { Text = "Логин админа:", AutoSize = true, Location = new Point(0, 0) };
            _txtUser = new TextBox { Location = new Point(0, 20), Size = new Size(280, 30), Font = new Font("Segoe UI", 10) };

            var lblPass = new Label { Text = "Пароль:", AutoSize = true, Location = new Point(0, 55) };
            _txtPass = new TextBox { Location = new Point(0, 75), Size = new Size(280, 30), Font = new Font("Segoe UI", 10), UseSystemPasswordChar = true };

            _panelAdminInputs.Controls.AddRange(new Control[] { lblUser, _txtUser, lblPass, _txtPass });

            // Кнопка входа
            _btnLogin = new Button
            {
                Text = "Войти",
                Location = new Point(40, 250),
                Size = new Size(280, 45),
                BackColor = Color.FromArgb(26, 115, 232),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.Click += BtnLogin_Click;

            Controls.AddRange(new Control[] { lblTitle, _cmbMode, _panelAdminInputs, _btnLogin });
        }

        // Событие при смене режима
        private void CmbMode_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cmbMode.SelectedIndex == 0) // Режим пользователя
            {
                _panelAdminInputs.Visible = false;
                _btnLogin.Location = new Point(40, 140); // Поднимаем кнопку вверх
                _btnLogin.Text = "Войти как гость";
                this.Size = new Size(380, 250); // Уменьшаем окно
            }
            else // Режим админа
            {
                _panelAdminInputs.Visible = true;
                _btnLogin.Location = new Point(40, 250); // Опускаем кнопку вниз
                _btnLogin.Text = "Войти";
                this.Size = new Size(380, 380); // Увеличиваем окно
            }
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            User? loggedInUser = null;

            if (_cmbMode.SelectedIndex == 0)
            {

                loggedInUser = new User
                {
                    Id = 0, // ID 0 означает гостя
                    Username = "Гость",
                    Role = UserRole.Tenant
                };
            }
            else
            {
                
                string login = _txtUser.Text.Trim();
                string pass = _txtPass.Text.Trim();

                if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
                {
                    MessageBox.Show("Заполните логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                loggedInUser = _userService.Login(login, pass);

                if (loggedInUser == null)
                {
                    MessageBox.Show("Неверный логин или пароль.\nПопробуйте: admin / 123", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            
            if (loggedInUser != null)
            {
                this.Hide();
                var mainForm = new MainForm(loggedInUser);
                mainForm.ShowDialog();
                this.Close();
            }
        }
    }
}