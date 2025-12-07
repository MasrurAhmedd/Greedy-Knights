using MASRUR;
using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace MASRUR
{
    public class MenuForm : Form
    {
        private Label lblWelcome;
        private NumericUpDown nudTime;
        private Button btnVsRobot, btnSolo, btnLeaderboard, btnLogout;
        private string username;
        private SoundPlayer backgroundMusic;

        public MenuForm(string user)
        {
            username = user;
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            DoubleBuffered = true;

            try
            {
                BackgroundImage = Image.FromFile("Assets\\menu_bg.jpg");
                BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch
            {
                BackColor = Color.Black;
            }

            Font = new Font("Segoe UI", 11);

            // Close Label
            var lblClose = new Label
            {
                Text = "X",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(Screen.PrimaryScreen.Bounds.Width - 40, 10),
                Cursor = Cursors.Hand
            };
            lblClose.Click += (s, e) => Application.Exit();
            Controls.Add(lblClose);
            
            // Central Panel
            Panel panel = new Panel
            {
                Size = new Size(600, 400),
                Location = new Point((Screen.PrimaryScreen.Bounds.Width - 600) / 2,
                                     (Screen.PrimaryScreen.Bounds.Height - 400) / 2),
                BackColor = Color.FromArgb(0, 0, 0, 0)
            };

            lblWelcome = new Label
            {
                Text = $"Welcome, {username}!",
                Font = new Font("Georgia", 20, FontStyle.Bold),
                ForeColor = Color.Blue,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };
            panel.Controls.Add(lblWelcome);

            // Time label and selector
            var lblTime = new Label
            {
                Text = "Set Time (seconds):",
                Location = new Point(50, 90),
                AutoSize = true,
                ForeColor = Color.Black
            };

            nudTime = new NumericUpDown
            {
                Minimum = 10,
                Maximum = 300,
                Value = 60,
                Location = new Point(230, 88),
                Width = 80,
                BackColor = Color.White
            };

            // Buttons
            btnVsRobot = CreateButton("Play vs Robot", new Point(170, 140), Color.OrangeRed, (s, e) => StartGame(true));
            btnSolo = CreateButton("Solo Play", new Point(170, 190), Color.SeaGreen, (s, e) => StartGame(false));
            btnLeaderboard = CreateButton("Leaderboard", new Point(170, 240), Color.SteelBlue, (s, e) => new LeaderboardForm().ShowDialog());
            btnLogout = CreateButton("Logout", new Point(170, 290), Color.Gray, (s, e) =>
            {
                backgroundMusic?.Stop();
                Hide();
                new LoginForm().Show();
            });

            panel.Controls.AddRange(new Control[] { lblTime, nudTime, btnVsRobot, btnSolo, btnLeaderboard, btnLogout });
            Controls.Add(panel);

            // Optional background music
            try
            {
                backgroundMusic = new SoundPlayer("Assets\\menu_music.wav");
                backgroundMusic.PlayLooping();
            }
            catch
            {
                // Silent if missing
            }
        }

        private void StartGame(bool vsRobot)
        {
            int duration = (int)nudTime.Value;
            backgroundMusic?.Stop();
            Hide();
            var game = new Form1(username, vsRobot, duration);
            game.FormClosed += (s, args) => this.Close();
            game.Show();
        }

        private Button CreateButton(string text, Point location, Color color, EventHandler onClick)
        {
            Button button = new Button
            {
                Text = text,
                Location = location,
                Width = 260,
                Height = 40,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            button.FlatAppearance.BorderSize = 0;
            button.MouseEnter += (s, e) => button.BackColor = ControlPaint.Dark(color);
            button.MouseLeave += (s, e) => button.BackColor = color;
            button.Click += onClick;
            return button;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            backgroundMusic?.Stop();
            base.OnFormClosed(e);
        }
    }
}
