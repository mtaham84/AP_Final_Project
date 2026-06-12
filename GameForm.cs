using System;
using System.Drawing;
using System.Windows.Forms;

namespace AP_Final_Project
{
    public class GameForm : Form
    {
        private Timer gameTimer = null!;
        private Button btnBack = null!;

        // موقعیت بازیکن (مستطیل)
        private float playerX = 400;
        private float playerY = 500;
        private const float playerSpeed = 5;
        private const int playerWidth = 40;
        private const int playerHeight = 40;

        // وضعیت کلیدها
        private bool moveLeft = false;
        private bool moveRight = false;
        private bool moveUp = false;
        private bool moveDown = false;

        public GameForm()
        {
            InitializeComponents();
            ApplyEquippedItems();
            SetupGameLoop();
        }

        private void InitializeComponents()
        {
            this.Text = "Game - Space Shooter";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.Black;
            this.DoubleBuffered = true; //减少闪烁

            btnBack = new Button()
            {
                Text = "← Back to Menu",
                Location = new System.Drawing.Point(10, 10),
                Size = new System.Drawing.Size(120, 30)
            };
            btnBack.Click += (s, e) => this.Close();

            this.Controls.Add(btnBack);
        }

        private void SetupGameLoop()
        {
            gameTimer = new Timer();
            gameTimer.Interval = 16; // ~60 FPS
            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            // مدیریت ورودی‌ها
            this.KeyDown += OnKeyDown;
            this.KeyUp += OnKeyUp;
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) moveLeft = true;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) moveRight = true;
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W) moveUp = true;
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S) moveDown = true;
        }

        private void OnKeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) moveLeft = false;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) moveRight = false;
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W) moveUp = false;
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S) moveDown = false;
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            // حرکت بازیکن
            if (moveLeft) playerX -= playerSpeed;
            if (moveRight) playerX += playerSpeed;
            if (moveUp) playerY -= playerSpeed;
            if (moveDown) playerY += playerSpeed;

            // محدودیت در مرزها (با در نظر گرفتن عرض/ارتفاع مستطیل)
            playerX = Math.Clamp(playerX, 0, this.ClientSize.Width - playerWidth);
            playerY = Math.Clamp(playerY, 0, this.ClientSize.Height - playerHeight);

            // درخواست بازرسم
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // رسم بازیکن به صورت یک مستطیل قرمز (بعداً با تصویر سفینه جایگزین می‌شود)
            using (Brush brush = new SolidBrush(Color.Red))
            {
                e.Graphics.FillRectangle(brush, playerX, playerY, playerWidth, playerHeight);
            }
            // می‌توانید متن نمایشی برای تست بنویسید
            e.Graphics.DrawString("Use Arrow Keys or WASD to move", 
                new Font("Arial", 10), Brushes.White, 10, 50);
        }

        private void ApplyEquippedItems()
        {
            var items = DatabaseHelper.GetShopItems();
            foreach (var item in items)
            {
                if (item.IsEquipped)
                {
                    if (item.Name == "Ship Skin - Red Eagle")
                    {
                        this.BackColor = Color.DarkRed;
                    }
                    else if (item.Name == "Background - Galaxy")
                    {
                        this.BackColor = Color.Navy;
                    }
                }
            }
        }
    }
}