using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MASRUR
{
    public class AdminDashboardForm : Form
    {
        private ListView lvUsers;
        private Button btnBan;
        private Button btnBack;

        public AdminDashboardForm()
        {
            Text = "Admin Dashboard";
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            DoubleBuffered = true;

            try
            {
                BackgroundImage = Image.FromFile("Assets\\admin_bg.jpg");
                BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch
            {
                BackColor = Color.Black;
            }

            // Close button
            var lblClose = new Label
            {
                Text = "X",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(Screen.PrimaryScreen.Bounds.Width - 40, 10),
                Cursor = Cursors.Hand
            };
            lblClose.Click += (s, e) => Application.Exit();
            Controls.Add(lblClose);

            Panel panel = new Panel
            {
                Size = new Size(700, 500),
                Location = new Point((Screen.PrimaryScreen.Bounds.Width - 700) / 2,
                                     (Screen.PrimaryScreen.Bounds.Height - 500) / 2),
                BackColor = Color.FromArgb(200, 0, 0, 0)
            };

            var title = new Label
            {
                Text = "Admin Control Panel",
                Font = new Font("Georgia", 22, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Height = 60,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panel.Controls.Add(title);

            lvUsers = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Size = new Size(660, 300),
                Location = new Point(20, 80),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            lvUsers.Columns.Add("Username", 150);
            lvUsers.Columns.Add("Password", 150);
            lvUsers.Columns.Add("Role", 150);
            lvUsers.Columns.Add("Banned", 100);

            // Handle dynamic button text when user is selected
            lvUsers.SelectedIndexChanged += (s, e) => UpdateBanButtonText();

            panel.Controls.Add(lvUsers);

            btnBan = CreateButton("Ban", new Point(180, 400), Color.IndianRed, (s, e) =>
            {
                if (lvUsers.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a user.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedUsername = lvUsers.SelectedItems[0].Text;
                var user = SignUpForm.Users.FirstOrDefault(x => x.Username == selectedUsername);

                if (user != null)
                {
                    user.IsBanned = !user.IsBanned;
                    MessageBox.Show($"User '{user.Username}' has been {(user.IsBanned ? "banned" : "unbanned")}.",
                        "Status Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefreshUserList();
                    UpdateBanButtonText();
                }
            });

            btnBack = CreateButton("Logout", new Point(360, 400), Color.Gray, (s, e) =>
            {
                Hide();
                new LoginForm().Show();
            });

            panel.Controls.Add(btnBan);
            panel.Controls.Add(btnBack);
            Controls.Add(panel);

            RefreshUserList();
        }

        private void UpdateBanButtonText()
        {
            if (lvUsers.SelectedItems.Count == 0)
            {
                btnBan.Text = "Ban";
                return;
            }

            var selectedUsername = lvUsers.SelectedItems[0].Text;
            var user = SignUpForm.Users.FirstOrDefault(x => x.Username == selectedUsername);

            if (user != null)
            {
                btnBan.Text = user.IsBanned ? "Unban" : "Ban";
            }
        }

        private Button CreateButton(string text, Point location, Color color, EventHandler onClick)
        {
            Button button = new Button
            {
                Text = text,
                Location = location,
                Width = 150,
                Height = 40,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            button.FlatAppearance.BorderSize = 0;
            button.MouseEnter += (s, e) => button.BackColor = ControlPaint.Dark(color);
            button.MouseLeave += (s, e) => button.BackColor = color;
            button.Click += onClick;
            return button;
        }

        private void RefreshUserList()
        {
            lvUsers.Items.Clear();
            foreach (var u in SignUpForm.Users)
            {
                var item = new ListViewItem(u.Username);
                item.SubItems.Add(u.Password);
                item.SubItems.Add(u.UserRole.ToString());
                item.SubItems.Add(u.IsBanned ? "Yes" : "No");
                lvUsers.Items.Add(item);
            }
        }
    }
}
