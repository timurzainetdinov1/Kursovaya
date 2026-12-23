using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp2.Controls;
using WinFormsApp2.Models;
using WinFormsApp2.Services;
using WinFormsApp2.Utils;

namespace WinFormsApp2.Forms
{
    public class AddApartmentForm : UserControl
    {
        private readonly User _currentUser;
        private readonly ApartmentService _apartmentService;
        private PictureBox _picPreview = null!;
        private TextBox _txtTitle = null!, _txtAddress = null!, _txtDistrict = null!, _txtCity = null!;
        private TextBox _txtPrice = null!, _txtRooms = null!, _txtArea = null!;
        private TextBox _txtOwnerName = null!, _txtOwnerContact = null!;
        private ComboBox _cmbHousingType = null!;
        private RichTextBox _txtDescription = null!;
        private string _selectedImagePath = string.Empty;

        public AddApartmentForm(ApartmentService apartmentService, User user)
        {
            _apartmentService = apartmentService;
            _currentUser = user;  // <-- ДОБАВЬ ЭТУ СТРОКУ
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Главный контейнер с отступами и прокруткой
            var mainContainer = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(250, 250, 250),
                // Padding: Left, Top, Right, Bottom. 
                // 120 слева сдвигает контент вправо, 80 сверху - вниз.
                Padding = new Padding(120, 80, 120, 80)
            };

            // Заголовок
            var lblTitle = new Label
            {
                Text = "➕ Добавить квартиру",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(32, 33, 36),
                AutoSize = true,
                Location = new Point(0, 0)
            };

            // Основная сетка (Таблица)
            var mainPanel = new TableLayoutPanel
            {
                Location = new Point(0, 60), // Отступ от заголовка
                AutoSize = true,
                ColumnCount = 2,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 30)
            };

            // Настройка колонок: 1-я для подписей (150px), 2-я для полей ввода
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            int row = 0;

            // Добавляем поля в таблицу
            AddField(mainPanel, row++, "Фото:", CreatePhotoControl());
            AddField(mainPanel, row++, "Название*", CreateTextBox(out _txtTitle));
            AddField(mainPanel, row++, "Адрес*", CreateTextBox(out _txtAddress));
            AddField(mainPanel, row++, "Район*", CreateTextBox(out _txtDistrict));
            AddField(mainPanel, row++, "Город*", CreateTextBox(out _txtCity));
            AddField(mainPanel, row++, "Тип жилья*", CreateComboBox(out _cmbHousingType, new[] { "Студия", "Квартира", "Апартаменты", "Дом", "Комната" }));
            AddField(mainPanel, row++, "Комнат*", CreateTextBox(out _txtRooms));
            AddField(mainPanel, row++, "Площадь (м²)*", CreateTextBox(out _txtArea));
            AddField(mainPanel, row++, "Цена (₽)*", CreateTextBox(out _txtPrice));
            AddField(mainPanel, row++, "Описание", CreateDescriptionBox(out _txtDescription));
            AddField(mainPanel, row++, "Владелец*", CreateTextBox(out _txtOwnerName));
            AddField(mainPanel, row++, "Контакт*", CreateTextBox(out _txtOwnerContact));

            // Кнопка "Опубликовать"
            var btnPublish = CreateButton();
            mainPanel.Controls.Add(btnPublish, 1, row);

            // Добавляем элементы в контейнер
            mainContainer.Controls.Add(lblTitle);
            mainContainer.Controls.Add(mainPanel);

            // Добавляем контейнер на саму форму
            Controls.Add(mainContainer);
        }

        private void AddField(TableLayoutPanel panel, int row, string labelText, Control inputControl)
        {
            var lbl = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(60, 60, 60),
                Anchor = AnchorStyles.Right,
                AutoSize = true,
                Margin = new Padding(0, 8, 15, 8),
                TextAlign = ContentAlignment.MiddleRight
            };

            panel.Controls.Add(lbl, 0, row);
            panel.Controls.Add(inputControl, 1, row);
        }

        private Control CreatePhotoControl()
        {
            // Создаем контейнер для фото и кнопки
            var container = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                Margin = new Padding(0, 6, 0, 10)
            };

            _picPreview = new PictureBox
            {
                Size = new Size(300, 200), // Четкий размер
                BackColor = Color.FromArgb(240, 240, 240),
                SizeMode = PictureBoxSizeMode.StretchImage, // ВАЖНО: Растягивает фото под размер рамки
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 10),
                // Добавляем текст-заглушку, если фото нет
                InitialImage = null
            };

            var btnUpload = new Button
            {
                Text = "📷 Загрузить фото",
                Size = new Size(150, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(240, 240, 240),
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9)
            };
            btnUpload.FlatAppearance.BorderSize = 1;
            btnUpload.FlatAppearance.BorderColor = Color.Gray;

            btnUpload.Click += (_, _) =>
            {
                using (var dlg = new OpenFileDialog())
                {
                    dlg.Filter = "Картинки|*.jpg;*.jpeg;*.png;*.bmp";
                    dlg.Title = "Выберите фотографию квартиры";

                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            // Загружаем картинку
                            Image img = Image.FromFile(dlg.FileName);
                            _picPreview.Image = img; // Присваиваем в PictureBox

                            _selectedImagePath = dlg.FileName;


                            btnUpload.Text = "✅ Фото загружено";
                            btnUpload.BackColor = Color.LightGreen;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка загрузки фото:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            };

            container.Controls.Add(_picPreview);
            container.Controls.Add(btnUpload);
            return container;
        }

        private TextBox CreateTextBox(out TextBox txt)
        {
            txt = new TextBox
            {
                Size = new Size(450, 35),
                Font = new Font("Segoe UI", 10),
                Margin = new Padding(0, 4, 0, 4)
            };
            return txt;
        }

        private ComboBox CreateComboBox(out ComboBox cmb, string[] items)
        {
            cmb = new ComboBox
            {
                Size = new Size(450, 35),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 4, 0, 4)
            };
            cmb.Items.AddRange(items);
            cmb.SelectedIndex = 0;
            return cmb;
        }

        private RichTextBox CreateDescriptionBox(out RichTextBox txt)
        {
            txt = new RichTextBox
            {
                Size = new Size(450, 100),
                Font = new Font("Segoe UI", 10),
                Margin = new Padding(0, 4, 0, 4)
            };
            return txt;
        }

        private Button CreateButton()
        {
            var btn = new Button
            {
                Text = "✅ Опубликовать",
                Size = new Size(220, 45),
                BackColor = Color.FromArgb(26, 115, 232),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 20, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += BtnPublish_Click;
            return btn;
        }

        private void BtnPublish_Click(object? sender, EventArgs e)
        {
            // 1. ВАЛИДАЦИЯ
            if (!ValidationHelper.ValidateRequired(_txtTitle.Text, "Название")) return;
            if (!ValidationHelper.ValidateRequired(_txtAddress.Text, "Адрес")) return;
            if (!ValidationHelper.ValidateRequired(_txtDistrict.Text, "Район")) return;
            if (!ValidationHelper.ValidateRequired(_txtCity.Text, "Город")) return;
            if (!ValidationHelper.ValidateRequired(_txtOwnerName.Text, "Имя владельца")) return;
            if (!ValidationHelper.ValidateRequired(_txtOwnerContact.Text, "Контакт")) return;
            if (!ValidationHelper.ValidatePositiveNumber(_txtRooms.Text, "Количество комнат", out int rooms)) return;
            if (!ValidationHelper.ValidatePositiveNumber(_txtArea.Text, "Площадь", out double area)) return;
            if (!ValidationHelper.ValidatePositiveNumber(_txtPrice.Text, "Цена", out decimal price)) return;

            string imagePathToSave = string.Empty;

            if (_picPreview.Image != null && !string.IsNullOrEmpty(_selectedImagePath))
            {
                try
                {
                    // Создаем папку Images если нет
                    string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                    if (!Directory.Exists(imagesFolder))
                    {
                        Directory.CreateDirectory(imagesFolder);
                    }

                    string fileName = $"apt_{DateTime.Now:yyyyMMdd_HHmmss}_{Path.GetFileName(_selectedImagePath)}";
                    string fullPath = Path.Combine(imagesFolder, fileName);
                    File.Copy(_selectedImagePath, fullPath, true);
                    imagePathToSave = fullPath; // Сохраняем полный путь
                    

                    MessageBox.Show($"Фото сохранено: {fileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения фото: {ex.Message}\n\nКвартира будет добавлена без фото.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    imagePathToSave = string.Empty;
                }
            }

            var newApt = new Apartment
            {
                Title = _txtTitle.Text.Trim(),
                Address = _txtAddress.Text.Trim(),
                District = _txtDistrict.Text.Trim(),
                City = _txtCity.Text.Trim(),
                HousingType = _cmbHousingType.SelectedItem?.ToString() ?? "Квартира",
                Rooms = rooms,
                Area = area,
                Price = price,
                Description = _txtDescription.Text.Trim(),
                OwnerName = _txtOwnerName.Text.Trim(),
                OwnerContact = _txtOwnerContact.Text.Trim(),
                OwnerId = _currentUser.Id, // ID текущего пользователя
                ImagePath = imagePathToSave, // Путь к фото
                Image = _picPreview.Image // Само изображение
            };

            _apartmentService.AddToDatabase(newApt);

            ToastNotification.Show("✅ Квартира успешно добавлена!", ToastType.Success, this.FindForm());

            // Очищаем форму
            _txtTitle.Clear();
            _txtAddress.Clear();
            _txtDistrict.Clear();
            _txtCity.Clear();
            _cmbHousingType.SelectedIndex = 0;
            _txtRooms.Clear();
            _txtArea.Clear();
            _txtPrice.Clear();
            _txtDescription.Clear();
            _txtOwnerName.Clear();
            _txtOwnerContact.Clear();
            _picPreview.Image = null;
            _selectedImagePath = string.Empty;
        }
    }
}