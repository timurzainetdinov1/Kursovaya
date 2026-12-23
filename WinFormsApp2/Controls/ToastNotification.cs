using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp2.Controls
{
    public class ToastNotification : Form
    {
        public ToastNotification(string message, ToastType type = ToastType.Info)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            Size = new Size(350, 80);
            BackColor = type switch
            {
                ToastType.Success => Color.FromArgb(76, 175, 80),
                ToastType.Error => Color.FromArgb(244, 67, 54),
                ToastType.Warning => Color.FromArgb(255, 152, 0),
                _ => Color.FromArgb(26, 115, 232)
            };

            var lbl = new Label
            {
                Text = message,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            Controls.Add(lbl);

            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 3000;
            timer.Tick += (s, e) => { Close(); timer.Stop(); };
            timer.Start();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            var owner = Owner ?? Application.OpenForms[0]!;
            Location = new Point(
                owner.Right - Width - 20,
                owner.Top + 20
            );
        }

        public static void Show(string message, ToastType type, Form? owner = null)
        {
            var toast = new ToastNotification(message, type);
            if (owner != null)
            {
                toast.Owner = owner;
            }
            toast.Show();
        }
    }

    public enum ToastType { Info, Success, Error, Warning }
}