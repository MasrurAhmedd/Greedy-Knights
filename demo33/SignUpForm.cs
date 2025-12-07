

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace MASRUR
{
    public class SignUpForm : Form
    {
        private TextBox txtNewUser, txtNewPass;
        private ComboBox cmbRole;
        private Button btnCreate, btnBack;
        private Label lblClose;
        private SoundPlayer backgroundMusic;

        public static List<User> Users = new List<User>();

        public SignUpForm()
        {
            // Full screen borderless window
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            DoubleBuffered = true;

            try
            {
                BackgroundImage = Image.FromFile("Assets\\login_bg.jpg");
                BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch
            {
                BackColor = Color.Black;
            }

            Font = new Font("Segoe UI", 11);

            // Custom close label
            lblClose = new Label
            {
                Text = "X",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(Screen.PrimaryScreen.Bounds.Width - 40, 10),
                Cursor = Cursors.Hand
            };
            lblClose.Click += (s, e) => Application.Exit();
            Controls.Add(lblClose);

            // Center panel
            Panel panel = new Panel
            {
                Size = new Size(500, 500),
                Location = new Point((Screen.PrimaryScreen.Bounds.Width - 500) / 2,
                                     (Screen.PrimaryScreen.Bounds.Height - 500) / 2),
                BackColor = Color.FromArgb(0, 30, 30, 30),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitle = new Label
            {
                Text = "Create an Account",
                Font = new Font("Georgia", 24, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 70
            };
            panel.Controls.Add(lblTitle);

            // Username
            var lblUser = new Label { Text = "Username", ForeColor = Color.Black, Location = new Point(80, 90) };
            txtNewUser = new TextBox { Location = new Point(80, 115), Width = 340, BackColor = Color.White };

            // Password
            var lblPass = new Label { Text = "Password", ForeColor = Color.Black, Location = new Point(80, 160) };
            txtNewPass = new TextBox { Location = new Point(80, 185), Width = 340, UseSystemPasswordChar = true, BackColor = Color.White };

            // Role
            var lblRole = new Label { Text = "Select Role", ForeColor = Color.Black, Location = new Point(80, 230) };
            cmbRole = new ComboBox
            {
                Location = new Point(80, 255),
                Width = 340,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White
            };
            cmbRole.Items.AddRange(Enum.GetNames(typeof(Role)));
            cmbRole.SelectedIndex = 0;

            // Buttons
            btnCreate = CreateButton("Create Account", new Point(80, 310), Color.ForestGreen, BtnCreate_Click);
            btnBack = CreateButton("Back to Login", new Point(80, 360), Color.DarkOrange, BtnBack_Click);

            panel.Controls.AddRange(new Control[]
            {
                lblUser, txtNewUser, lblPass, txtNewPass,
                lblRole, cmbRole, btnCreate, btnBack
            });

            Controls.Add(panel);

            try
            {
                backgroundMusic = new SoundPlayer("Assets\\retro_music.wav");
                backgroundMusic.PlayLooping();
            }
            catch
            {
                // Silent fail if music doesn't load
            }
        }

        private Button CreateButton(string text, Point location, Color color, EventHandler onClick)
        {
            Button button = new Button
            {
                Text = text,
                Location = location,
                Width = 340,
                Height = 38,
                BackColor = color,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            button.FlatAppearance.BorderSize = 0;
            button.MouseEnter += (s, e) => button.BackColor = ControlPaint.Dark(color);
            button.MouseLeave += (s, e) => button.BackColor = color;
            button.Click += onClick;
            return button;
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            var user = txtNewUser.Text.Trim();
            var pass = txtNewPass.Text;
            var role = (Role)Enum.Parse(typeof(Role), cmbRole.SelectedItem.ToString());

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please enter both username and password.", "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Users.Any(u => u.Username.Equals(user, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Username already exists. Try a different one.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Users.Add(new User(user, pass, role));
            MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            backgroundMusic?.Stop();
            Hide();
            new LoginForm().Show();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            backgroundMusic?.Stop();
            Hide();
            new LoginForm().Show();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            backgroundMusic?.Stop();
            base.OnFormClosed(e);
        }

        public static bool ValidateCredentials(string user, string pass, out Role role)
        {
            var u = Users.FirstOrDefault(x => x.Username == user && x.Password == pass);
            if (u != null && !u.IsBanned)
            {
                role = u.UserRole;
                return true;
            }
            role = Role.Player;
            return false;
        }
    }
}