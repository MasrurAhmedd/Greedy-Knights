

using System;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace MASRUR
{
    public class LoginForm : Form
    {
        private TextBox txtUser, txtPass;
        private Button btnLogin, btnSignUp, btnExit;
        private Label lblClose;
        private SoundPlayer backgroundMusic;

        public LoginForm()
        {
            // Full screen without border
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            DoubleBuffered = true;

            // Set background image
            try
            {
                BackgroundImage = Image.FromFile("Assets\\login_bg.jpg");
                BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch
            {
                BackColor = Color.Black;
            }

            Font = new Font("Segoe UI", 11, FontStyle.Regular);

            // Custom close "X" label
            lblClose = new Label
            {
                Text = "X",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                AutoSize = true,
                Location = new Point(Screen.PrimaryScreen.Bounds.Width - 40, 10)
            };
            lblClose.Click += (s, e) => Application.Exit();
            Controls.Add(lblClose);

            // Center panel
            Panel panel = new Panel
            {
                Size = new Size(450, 450),
                Location = new Point((Screen.PrimaryScreen.Bounds.Width - 450) / 2,
                                     (Screen.PrimaryScreen.Bounds.Height - 450) / 2),
                BackColor = Color.FromArgb(0, 30, 30, 30),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitle = new Label
            {
                Text = "Greedy Knights",
                Font = new Font("Georgia", 26, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 70
            };
            panel.Controls.Add(lblTitle);

            Label lblUser = new Label
            {
                Text = "Username",
                ForeColor = Color.Black,
                Location = new Point(60, 100),
                AutoSize = true
            };
            txtUser = new TextBox
            {
                Location = new Point(60, 125),
                Width = 330,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            Label lblPass = new Label
            {
                Text = "Password",
                ForeColor = Color.Black,
                Location = new Point(60, 170),
                AutoSize = true
            };
            txtPass = new TextBox
            {
                Location = new Point(60, 195),
                Width = 330,
                UseSystemPasswordChar = true,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            btnLogin = CreateButton("Login", new Point(60, 250), Color.Gold, BtnLogin_Click);
            btnSignUp = CreateButton("Sign Up", new Point(60, 300), Color.DodgerBlue, BtnSignUp_Click);
            btnExit = CreateButton("Exit", new Point(60, 350), Color.IndianRed, (s, e) => Application.Exit());

            panel.Controls.AddRange(new Control[]
            {
                lblUser, txtUser, lblPass, txtPass, btnLogin, btnSignUp, btnExit
            });

            Controls.Add(panel);

            // Load music
            try
            {
                backgroundMusic = new SoundPlayer("Assets\\retro_music.wav");
                backgroundMusic.PlayLooping();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading music: " + ex.Message);
            }
        }

        private Button CreateButton(string text, Point location, Color color, EventHandler onClick)
        {
            Button button = new Button
            {
                Text = text,
                Location = location,
                Width = 330,
                Height = 35,
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Black
            };
            button.FlatAppearance.BorderSize = 0;
            button.MouseEnter += (s, e) => button.BackColor = ControlPaint.Dark(color);
            button.MouseLeave += (s, e) => button.BackColor = color;
            button.Click += onClick;
            return button;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text;

            if (SignUpForm.Users.Any(u => u.Username == user && u.IsBanned))
            {
                MessageBox.Show("Your account has been banned.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (SignUpForm.ValidateCredentials(user, pass, out Role role))
            {
                backgroundMusic?.Stop();
                Hide();

                Form nextForm = null;
                switch (role)
                {
                    case Role.Admin:
                        nextForm = new AdminDashboardForm();
                        break;
                    case Role.Moderator:
                        nextForm = new ModeratorDashboardForm();
                        break;
                    default:
                        nextForm = new MenuForm(user);
                        break;
                }

                nextForm.FormClosed += (s, a) => Close();
                nextForm.Show();
            }
            else
            {
                MessageBox.Show("Invalid credentials.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSignUp_Click(object sender, EventArgs e)
        {
            backgroundMusic?.Stop();
            Hide();

            var signup = new SignUpForm();
            signup.FormClosed += (s, a) =>
            {
                Show();
                backgroundMusic?.PlayLooping();
            };
            signup.Show();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            backgroundMusic?.Stop();
            base.OnFormClosed(e);
        }
    }
}