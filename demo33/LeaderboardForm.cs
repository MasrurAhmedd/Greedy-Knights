using System;
using System.Drawing;
using System.Windows.Forms;
using MASRUR; 

namespace MASRUR
{
    public class LeaderboardForm : Form
    {
        private ListView listView;
        private Button btnBack;

        public LeaderboardForm()
        {
            Text = "🏆 Leaderboard";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(400, 400);
            BackColor = Color.LightGoldenrodYellow;

            listView = new ListView
            {
                Dock = DockStyle.Top,
                Height = 320,
                View = View.Details,
                FullRowSelect = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.LemonChiffon
            };
            listView.Columns.Add("Rank", 60);
            listView.Columns.Add("Player", 180);
            listView.Columns.Add("Score", 120);
            
            var topPlayers = Leaderboard.GetTop();
            for (int i = 0; i < topPlayers.Count; i++)
            {
                var name = topPlayers[i].Name;
                var score = topPlayers[i].Score;
                var item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(name);
                item.SubItems.Add(score.ToString());
                listView.Items.Add(item);
            }

            btnBack = new Button
            {
                Text = "Back",
                Dock = DockStyle.Bottom,
                Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.Goldenrod,
                ForeColor = Color.White
            };
            btnBack.Click += (s, e) => Close();

            Controls.Add(listView);
            Controls.Add(btnBack);
        }
    }
}
