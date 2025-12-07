using MASRUR;
using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace MASRUR
{
    public class ModeratorDashboardForm : Form
    {
        private ComboBox cmbCharacter;
        private ComboBox cmbMusic;
        private TextBox txtAd;
        private Button btnApplyCharacter, btnApplyAd, btnApplyMusic, btnBack;
        private Label lblClose;
        private SoundPlayer backgroundMusic;

        public ModeratorDashboardForm()
        {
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

            Panel panel = new Panel
            {
                Size = new Size(600, 500),
                Location = new Point((Screen.PrimaryScreen.Bounds.Width - 600) / 2,
                                     (Screen.PrimaryScreen.Bounds.Height - 500) / 2),
                BackColor = Color.FromArgb(180, 20, 20, 20)
            };

            Label lblTitle = new Label
            {
                Text = "Moderator Dashboard",
                Font = new Font("Georgia", 24, FontStyle.Bold),
                ForeColor = Color.Gold,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 70
            };
            panel.Controls.Add(lblTitle);

            // Character selection
            var lblChar = new Label { Text = "Player Character:", Location = new Point(50, 90), ForeColor = Color.White };
            cmbCharacter = new ComboBox
            {
                Location = new Point(200, 90),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White
            };
            cmbCharacter.Items.AddRange(new object[] {
                "Knight Blue", "Knight Red", "Knight Green", "Knight Gold"
            });
            cmbCharacter.SelectedItem = GameSettings.PlayerCharacter;

            btnApplyCharacter = CreateButton("Apply Character", new Point(200, 130), Color.MediumSeaGreen, (s, e) =>
            {
                GameSettings.PlayerCharacter = cmbCharacter.SelectedItem.ToString();
                MessageBox.Show("Player character updated!", "Character Applied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            // Ad section
            var lblAd = new Label { Text = "Ad Banner Text:", Location = new Point(50, 190), ForeColor = Color.White };
            txtAd = new TextBox
            {
                Location = new Point(200, 190),
                Width = 300,
                BackColor = Color.White
            };
            btnApplyAd = CreateButton("Apply Ad", new Point(200, 230), Color.SteelBlue, (s, e) =>
            {
                GameSettings.AdMessage = txtAd.Text;
                MessageBox.Show("Ad message updated!", "Ad Applied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            // Music selection
            var lblMusic = new Label { Text = "Game Music:", Location = new Point(50, 290), ForeColor = Color.White };
            cmbMusic = new ComboBox
            {
                Location = new Point(200, 290),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White
            };
            cmbMusic.Items.AddRange(new object[] { "Retro", "Fantasy" });
            cmbMusic.SelectedItem = GameSettings.MusicChoice;

            btnApplyMusic = CreateButton("Apply Music", new Point(200, 330), Color.Orange, (s, e) =>
            {
                GameSettings.MusicChoice = cmbMusic.SelectedItem.ToString();
                MessageBox.Show("Game music updated!", "Music Applied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            // Back/Logout
            btnBack = CreateButton("Logout", new Point(250, 400), Color.IndianRed, (s, e) =>
            {
                backgroundMusic?.Stop();
                Hide();
                new LoginForm().Show();
            });

            panel.Controls.AddRange(new Control[]
            {
                lblChar, cmbCharacter, btnApplyCharacter,
                lblAd, txtAd, btnApplyAd,
                lblMusic, cmbMusic, btnApplyMusic,
                btnBack
            });

            Controls.Add(panel);

            try
            {
                backgroundMusic = new SoundPlayer("Assets\\retro_music.wav");
                backgroundMusic.PlayLooping();
            }
            catch { }
        }

        private Button CreateButton(string text, Point location, Color color, EventHandler onClick)
        {
            Button button = new Button
            {
                Text = text,
                Location = location,
                Width = 300,
                Height = 38,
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
