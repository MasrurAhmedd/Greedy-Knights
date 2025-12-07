using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace MASRUR
{
    public class Form1 : Form
    {
        private readonly string username;
        private readonly bool vsRobot;
        private readonly int initialDuration;


    private IContainer components;
        private Timer gameTimer, countdownTimer, powerUpTimer, enemySpawnTimer;
        private Label lblP1, lblP2, lblTime, lblAd;
        private Button btnRestart, btnBack;

        private Player player1, player2;
        private Rectangle coin;
        private Rectangle speedBoost;
        private List<Rectangle> enemies = new List<Rectangle>();
        private List<Rectangle> obstacles = new List<Rectangle>();

        private int coinSize = 24;
        private int remainingSeconds;
        private bool p1L, p1R, p1U, p1D;
        private bool p1JumpPressed;

        private Random rand = new Random();

        private Image backgroundTile, coinSprite, knightBlue, knightRed;
        private Image treeImage, houseImage, speedBoostImage, enemyImage;

        private Point p1Start = new Point(50, 300);
        private Point p2Start = new Point(718, 300);

        private SoundPlayer gameMusic;

        public Form1(string user, bool vsRobotMode, int duration)
        {
            username = user;
            vsRobot = vsRobotMode;
            initialDuration = duration;
            remainingSeconds = duration;

            LoadAssets();
            InitializeComponent();
        }

        private void LoadAssets()
        {
            backgroundTile = Image.FromFile("Assets/grass_tile.png");
            coinSprite = Image.FromFile("Assets/coin.png");
            knightBlue = Image.FromFile("Assets/knight_blue.png");
            knightRed = Image.FromFile("Assets/knight_red.png");
            treeImage = Image.FromFile("Assets/tree.png");
            houseImage = Image.FromFile("Assets/house.png");
            speedBoostImage = Image.FromFile("Assets/speed.jpg");
            enemyImage = Image.FromFile("Assets/enemy.png");
            try
            {
                gameMusic = new SoundPlayer("Assets/retro_music.wav");
                gameMusic.PlayLooping();
            }
            catch { }
        }

        private void InitializeComponent()
        {
            components = new Container();

            gameTimer = new Timer(components) { Interval = 20 };
            gameTimer.Tick += OnGameTick;

            countdownTimer = new Timer(components) { Interval = 1000 };
            countdownTimer.Tick += OnCountdownTick;

            powerUpTimer = new Timer(components) { Interval = 7000 };
            powerUpTimer.Tick += (s, args) => SpawnSpeedBoost();

            enemySpawnTimer = new Timer(components) { Interval = 10000 };
            enemySpawnTimer.Tick += (s, args) => SpawnEnemy();

            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            BackColor = Color.FromArgb(30, 30, 30);
            DoubleBuffered = true;
            KeyPreview = true;

            lblAd = new Label
            {
                Text = GameSettings.AdMessage,
                Font = new Font("Segoe UI", 14, FontStyle.Italic),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(10,22, 0, 0)
            };

            lblP1 = new Label { Font = new Font("Arial", 16, FontStyle.Bold), ForeColor = Color.DeepSkyBlue, AutoSize = true };
            lblP2 = new Label { Font = new Font("Arial", 16, FontStyle.Bold), ForeColor = Color.OrangeRed, AutoSize = true };
            lblTime = new Label { Font = new Font("Arial", 16, FontStyle.Bold), ForeColor = Color.White, AutoSize = true };

            btnRestart = new Button
            {
                Text = "⟳ Restart",
                Width = 140,
                Height = 40,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnRestart.FlatAppearance.BorderSize = 0;
            btnRestart.Click += (s, e) => RestartGame();

            btnBack = new Button
            {
                Text = "← Menu",
                Width = 140,
                Height = 40,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) =>
            {
                gameMusic?.Stop();
                Hide();
                new MenuForm(username).Show();
            };

            var topPanel = new TableLayoutPanel
            {
                ColumnCount = 5,
                RowCount = 1,
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(40, 40, 40)
            };

            for (int i = 0; i < 5; i++)
                topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

            topPanel.Controls.Add(lblP1, 0, 0);
            topPanel.Controls.Add(lblTime, 1, 0);
            topPanel.Controls.Add(lblP2, 2, 0);
            topPanel.Controls.Add(btnRestart, 3, 0);
            topPanel.Controls.Add(btnBack, 4, 0);

            Controls.Add(lblAd);
            Controls.Add(topPanel);

            Text = vsRobot ? "Greedy Knights - Vs Robot Mode" : "Greedy Knights - Solo Mode";
            Load += OnLoad;
            KeyDown += OnKeyDown;
            KeyUp += OnKeyUp;

            gameTimer.Start();
            powerUpTimer.Start();
            enemySpawnTimer.Start();
        }

        private void OnLoad(object sender, EventArgs e)
        {
            player1 = new Player(p1Start, 40, 5, knightBlue);
            if (vsRobot)
                player2 = new Player(p2Start, 40, 4, knightRed);

            SpawnCoin();
            SpawnSpeedBoost();
            SpawnEnemy();
            UpdateLabels();
            countdownTimer.Start();
        }

        private void SpawnCoin()
        {
            coin = new Rectangle(
                rand.Next(0, ClientSize.Width - coinSize),
                rand.Next(40, ClientSize.Height - coinSize),
                coinSize, coinSize);
        }

        private void SpawnSpeedBoost()
        {
            speedBoost = new Rectangle(
                rand.Next(0, ClientSize.Width - 32),
                rand.Next(60, ClientSize.Height - 32),
                32, 32);
        }

        private void SpawnEnemy()
        {
            if (enemies.Count >= 5) return;

            Rectangle newEnemy;
            int attempts = 0;

            do
            {
                newEnemy = new Rectangle(
                    rand.Next(0, ClientSize.Width - 48),
                    rand.Next(80, ClientSize.Height - 48),
                    48, 48);
                attempts++;
                if (attempts > 20) return;

            } while (
                obstacles.Any(o => o.IntersectsWith(newEnemy)) ||
                newEnemy.IntersectsWith(player1.Bounds) ||
                (vsRobot && newEnemy.IntersectsWith(player2.Bounds)) ||
                newEnemy.IntersectsWith(coin)
            );

            enemies.Add(newEnemy);
        }

        private void RestartGame()
        {
            remainingSeconds = initialDuration;
            player1.Score = 0;
            player1.ResetPosition(p1Start);
            player1.ResetSpeed();

            if (vsRobot)
            {
                player2.Score = 0;
                player2.ResetPosition(p2Start);
            }

            enemies.Clear();
            SpawnEnemy();
            SpawnCoin();
            SpawnSpeedBoost();
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            lblP1.Text = $"You: {player1.Score}";
            lblTime.Text = $"Time: {remainingSeconds}";
            lblAd.Text = GameSettings.AdMessage;
            if (vsRobot) lblP2.Text = $"Robot: {player2.Score}";
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.A: p1L = true; break;
                case Keys.D: p1R = true; break;
                case Keys.W: p1U = true; break;
                case Keys.S: p1D = true; break;
                case Keys.J: p1JumpPressed = true; break;
            }
        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.A: p1L = false; break;
                case Keys.D: p1R = false; break;
                case Keys.W: p1U = false; break;
                case Keys.S: p1D = false; break;
                case Keys.J: p1JumpPressed = false; break;
            }
        }

        private void OnGameTick(object sender, EventArgs e)
        {
            if (p1JumpPressed)
                player1.StartJump();

            player1.Move(p1L, p1R, p1U, p1D, ClientSize, obstacles);

            if (vsRobot)
            {
                bool left = player2.Bounds.X > coin.X;
                bool right = player2.Bounds.X < coin.X;
                bool up = player2.Bounds.Y > coin.Y;
                bool down = player2.Bounds.Y < coin.Y;
                player2.Move(left, right, up, down, ClientSize, obstacles);
            }
            if (player1.Bounds.IntersectsWith(coin))
            {
                player1.Score++;
                SpawnCoin();
                UpdateLabels();
            }
            else if (vsRobot && player2.Bounds.IntersectsWith(coin))
            {
                player2.Score++;
                SpawnCoin();
                UpdateLabels();
            }

            if (player1.Bounds.IntersectsWith(speedBoost))
            {
                player1.ApplySpeedBoost(10);
                speedBoost = Rectangle.Empty;

                Timer t = new Timer { Interval = 3000 };
                t.Tick += (s, args) =>
                {
                    player1.ResetSpeed();
                    t.Stop();
                };
                t.Start();
            }

            foreach (var enemy in enemies)
            {
                if (!player1.IsJumping && enemy.IntersectsWith(player1.Bounds))
                {
                    player1.ResetPosition(p1Start);
                    break;
                }
                if (vsRobot && enemy.IntersectsWith(player2.Bounds))
                {
                    player2.ResetPosition(p2Start);
                    break;
                }
            }

            if (vsRobot && player1.Bounds.IntersectsWith(player2.Bounds))
            {
                player1.ResetPosition(p1Start);
                player2.ResetPosition(p2Start);
            }

            Invalidate();
        }

        private void OnCountdownTick(object sender, EventArgs e)
        {
            remainingSeconds--;
            if (remainingSeconds <= 0) EndGame();
            lblTime.Text = $"Time: {remainingSeconds}";
        }

        private void EndGame()
        {
            gameTimer.Stop();
            countdownTimer.Stop();
            powerUpTimer.Stop();
            enemySpawnTimer.Stop();
            gameMusic?.Stop();

            Leaderboard.AddEntry(username, player1.Score);

            string result = vsRobot
                ? (player1.Score > player2.Score ? "You win!" : player2.Score > player1.Score ? "Robot wins!" : "It's a tie!")
                : $"Your score: {player1.Score}";

            MessageBox.Show(result, "Game Over");
            Hide();
            new MenuForm(username).Show();
            //Application.Exit();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            for (int x = 0; x < Width; x += backgroundTile.Width)
                for (int y = 30; y < Height; y += backgroundTile.Height)
                    e.Graphics.DrawImage(backgroundTile, x, y);

            foreach (var obst in obstacles)
            {
                var img = ((obst.X / 64 + obst.Y / 64) % 2 == 0) ? treeImage : houseImage;
                e.Graphics.DrawImage(img, obst);
            }

            player1.Draw(e.Graphics);
            if (vsRobot) player2.Draw(e.Graphics);
            e.Graphics.DrawImage(coinSprite, coin);

            if (speedBoost != Rectangle.Empty)
                e.Graphics.DrawImage(speedBoostImage, speedBoost);

            foreach (var enemy in enemies)
                e.Graphics.DrawImage(enemyImage, enemy);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
    }


}
