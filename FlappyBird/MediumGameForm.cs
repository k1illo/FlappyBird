using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlappyBird;

namespace FlappyBird
{
    public partial class MediumGameForm : Form
    {
        private PictureBox coinBox = new PictureBox();
        private Random coinRandom = new Random();
        private bool isCoinActive = false;

        // Настройки для СРЕДНЕГО уровня:
        private int coinSpawnChance = 60; // Появляются чаще (60% шанс)
        private int coinBonusPoints = 10; // Добавляют +10 очков

        public bool GoToMainMenu { get; private set; } = false;
        public bool GoToLevels { get; private set; } = false;
        public int SessionBestScore { get; set; } = 0;

        private bool startedFromLevels;
        private Image bgSourceImage;
        private Bitmap cachedBackground;
        private Image bottomPipeFlipped;

        // === ФИЗИКА (как в реальной Flappy Bird) ===
        private float gravity = 0.55f;          // Мягче падение
        private float jumpForce = -9.2f;        // Прыжок чуть слабее — меньше рывок
        private float velocity = 0f;
        private float maxFallSpeed = 14f;       // Мягче терминальная скорость
        private float rotationAngle = 0f;
        private float targetRotation = 0f;


        // Сглаживание визуальной позиции (убирает дрожание)
        private float visualY = 0f;
        private float visualVelocity = 0f;

        // === АНИМАЦИЯ КРЫЛЬЕВ ===
        private int wingFrame = 0;
        private int wingTick = 0;
        private int wingFlapCounter = 0;        // Счётчик кадров после прыжка

        // === СЛОЖНЫЙ УРОВЕНЬ ===
        private int basePipeSpeed = 9;
        private int pipeSpeed = 9;
        private int lastTopHeight = 200;
        private int score = 0;

        // Две пары труб для бесшовного потока
        private PictureBox[] topPipes = new PictureBox[2];
        private PictureBox[] bottomPipes = new PictureBox[2];
        private bool[] pipeScored = new bool[2];

        private int pipeWidth = 170;
        private int pipeGap = 140;              // Очень узкий проём
        private int pipeSpacing = 370;          // Трубы идут часто
        private int speedWaveTick = 0;

        private Random rand = new Random();

        public MediumGameForm(int bestScore, bool fromLevels = false)
        {
            InitializeComponent();
            MusicManager.StopMusic(); // <-- Вписать сюда (музыка выключится, когда начнётся уровень)
            coinBox.Size = new Size(75, 75);
            coinBox.SizeMode = PictureBoxSizeMode.StretchImage;
            coinBox.BackColor = Color.Transparent;
            coinBox.Image = Properties.Resources.coin;
            coinBox.Visible = false;
            this.Controls.Add(coinBox);
            coinBox.BringToFront();


            // <-- Вписать эту строчку тоже сюда (музыка сама включится обратно, как только окно уровня закроется)
            this.FormClosed += (s, e) => MusicManager.PlayMenuMusic();
            SessionBestScore = bestScore;
            startedFromLevels = fromLevels;

            // 1. Забираем фон из формы
            bgSourceImage = this.BackgroundImage;
            this.BackgroundImage = null;

            // 2. Включаем максимальную буферизацию без мерцания
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ClientSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Прячем всё из дизайнера
            foreach (Control c in this.Controls)
            {
                c.Visible = false;
            }

            // Подписка на таймер
            gameTimer.Tick -= gameTimer_Tick;
            gameTimer.Tick += gameTimer_Tick;
            gameTimer.Interval = 20;
            gameTimer.Start();

            // Подписка на клик мышкой
            this.MouseDown -= MediumGameForm_MouseDown;
            this.MouseDown += MediumGameForm_MouseDown;

            bottomPipeFlipped = (Image)Properties.Resources.Top.Clone();
            bottomPipeFlipped.RotateFlip(RotateFlipType.RotateNoneFlipY);

            UpdateCachedBackground();
            ResetGame();
        }


        private void UpdateCachedBackground()
        {
            if (bgSourceImage == null || this.ClientSize.Width <= 0 || this.ClientSize.Height <= 0)
                return;

            cachedBackground?.Dispose();
            cachedBackground = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);

            using (Graphics g = Graphics.FromImage(cachedBackground))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.DrawImage(bgSourceImage, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
            }
        }

        private void CreatePipes()
        {
            for (int i = 0; i < 2; i++)
            {
                if (topPipes[i] == null)
                {
                    topPipes[i] = new PictureBox
                    {
                        Image = Properties.Resources.Top,
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        BackColor = Color.Transparent
                    };
                    this.Controls.Add(topPipes[i]);
                }

                if (bottomPipes[i] == null)
                {
                    bottomPipes[i] = new PictureBox
                    {
                        Image = Properties.Resources.Bottom,
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        BackColor = Color.Transparent
                    };
                    this.Controls.Add(bottomPipes[i]);
                }
            }

            picBird.BringToFront();
        }

        private void SpawnPipePair(int index, int startX)
        {
            if (topPipes[index] == null) topPipes[index] = new PictureBox();
            if (bottomPipes[index] == null) bottomPipes[index] = new PictureBox();

            int margin = 60;
            int maxTopHeight = this.ClientSize.Height - pipeGap - margin;
            int maxStep = 210; // Большие перепады по вертикали

            int minAllowed = Math.Max(margin, lastTopHeight - maxStep);
            int maxAllowed = Math.Min(maxTopHeight, lastTopHeight + maxStep);

            if (maxAllowed <= minAllowed)
            {
                minAllowed = margin;
                maxAllowed = maxTopHeight;
            }

            int topHeight = rand.Next(minAllowed, maxAllowed);
            lastTopHeight = topHeight;

            topPipes[index].Location = new Point(startX, 0);
            topPipes[index].Size = new Size(pipeWidth, topHeight);

            int bottomY = topHeight + pipeGap;
            int bottomHeight = this.ClientSize.Height - bottomY;

            bottomPipes[index].Location = new Point(startX, bottomY);
            bottomPipes[index].Size = new Size(pipeWidth, bottomHeight);

            pipeScored[index] = false;
        }

        private void Jump()
        {
            velocity = jumpForce;
            // Запускаем быстрый взмах крыльев (4 кадра)
            wingFlapCounter = 4;
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // 1. Колебание скорости труб
            speedWaveTick++;
            double wave = Math.Sin(speedWaveTick * 0.06);
            int effectiveSpeed = basePipeSpeed + (wave > 0.3 ? 1 : 0);

            // 2. ПЛАВНАЯ ФИЗИКА ПТИЧКИ
            velocity += gravity;
            if (velocity > maxFallSpeed) velocity = maxFallSpeed;

            // Обновляем целевую позицию
            float newTop = picBird.Top + velocity;

            // Мягкий потолок
            if (newTop < 0)
            {
                newTop = 0;
                velocity = 0;
            }

            picBird.Top = (int)Math.Round(newTop);

            // 3. НАКЛОН (плавная интерполяция)
            float desiredAngle;
            if (velocity < 0)
            {
                // Летим вверх — нос задирается
                desiredAngle = -22f;
            }
            else
            {
                // Падаем — клюём вниз, но плавно
                desiredAngle = Math.Min(85f, velocity * 3.2f);
            }

            // Плавное сглаживание угла
            rotationAngle += (desiredAngle - rotationAngle) * 0.12f;

            // 4. АНИМАЦИЯ КРЫЛЬЕВ (без резкого ScaleTransform)
            if (wingFlapCounter > 0)
            {
                wingTick++;
                if (wingTick % 2 == 0)
                {
                    wingFrame = (wingFrame + 1) % 3;
                    wingFlapCounter--;
                }
            }
            else
            {
                wingFrame = 0;
            }

            // 5. ХИТБОКС ПТИЧКИ
            int hitboxOffsetX = 12;
            int hitboxOffsetY = 10;
            int hitboxWidth = picBird.Width - 24;
            int hitboxHeight = picBird.Height - 20;

            Rectangle birdHitbox = new Rectangle(
                picBird.Left + hitboxOffsetX,
                picBird.Top + hitboxOffsetY,
                hitboxWidth,
                hitboxHeight
            );

            int birdCenterX = picBird.Left + (picBird.Width / 2);

            // 6. ТРУБЫ, ОЧКИ, СТОЛКНОВЕНИЯ
            for (int i = 0; i < topPipes.Length; i++)
            {
                if (topPipes[i] == null) continue;

                topPipes[i].Left -= effectiveSpeed;
                bottomPipes[i].Left -= effectiveSpeed;

                if (!pipeScored[i] && topPipes[i].Right < birdCenterX)
                {
                    score++;
                    pipeScored[i] = true;

                    if (score > SessionBestScore)
                        SessionBestScore = score;

                    if (score % 2 == 0)
                        basePipeSpeed++;
                }

                if (topPipes[i].Right < 0)
                {
                    int maxRightX = 0;
                    for (int j = 0; j < topPipes.Length; j++)
                    {
                        if (topPipes[j] != null && topPipes[j].Left > maxRightX)
                            maxRightX = topPipes[j].Left;
                    }

                    SpawnPipePair(i, maxRightX + pipeSpacing);

                    // Спавн монетки при появлении новой пары труб
                    if (!isCoinActive && coinRandom.Next(1, 101) <= coinSpawnChance)
                    {
                        isCoinActive = true;
                        coinBox.Visible = true;
                        coinBox.Left = topPipes[i].Left + (topPipes[i].Width / 2) - (coinBox.Width / 2);
                        int gapCenter = (topPipes[i].Bottom + bottomPipes[i].Top) / 2;
                        coinBox.Top = gapCenter - (coinBox.Height / 2);
                        coinBox.BringToFront();
                    }
                }

                Rectangle topHitbox = Rectangle.Inflate(topPipes[i].Bounds, -10, -4);
                Rectangle bottomHitbox = Rectangle.Inflate(bottomPipes[i].Bounds, -10, -4);

                if (birdHitbox.IntersectsWith(topHitbox) || birdHitbox.IntersectsWith(bottomHitbox))
                {
                    ShowGameOver();
                    return;
                }
            }

            // 7. ДВИЖЕНИЕ И СБОР МОНЕТКИ (вынесено из цикла труб, скорость синхронизирована с effectiveSpeed)
            if (isCoinActive)
            {
                coinBox.Left -= effectiveSpeed;

                if (birdHitbox.IntersectsWith(coinBox.Bounds))
                {
                    MusicManager.PlayCoin();
                    score += coinBonusPoints;

                    if (score > SessionBestScore)
                    {
                        SessionBestScore = score;
                    }

                    isCoinActive = false;
                    coinBox.Visible = false;
                }
                else if (coinBox.Right < 0)
                {
                    isCoinActive = false;
                    coinBox.Visible = false;
                }
            }

            // 8. Проигрыш при падении
            if (birdHitbox.Bottom >= this.ClientSize.Height)
            {
                ShowGameOver();
                return;
            }

            this.Invalidate();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Space || keyData == Keys.Up)
            {
                MusicManager.PlayJump();
                Jump();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void MediumGameForm_MouseDown(object sender, MouseEventArgs e)
        {
            Jump();
        }

        private void ResetGame()
        {
            isCoinActive = false;
            coinBox.Visible = false;
            visualY = picBird.Top;
            visualVelocity = 0f;
            rotationAngle = 0f;
            targetRotation = 0f;
            score = 0;
            velocity = 0f;
            rotationAngle = 0f;
            speedWaveTick = 0;
            wingFrame = 0;
            wingFlapCounter = 0;

            // Сложный уровень: высокая базовая скорость
            basePipeSpeed = Math.Max(9, this.ClientSize.Width / 150);
            pipeSpeed = basePipeSpeed;

            picBird.Location = new Point((int)(this.ClientSize.Width * 0.12), this.ClientSize.Height / 2);

            int dynamicSpacing = (int)(this.ClientSize.Width * 0.62);
            SpawnPipePair(0, this.ClientSize.Width + 50);
            SpawnPipePair(1, this.ClientSize.Width + 50 + dynamicSpacing);

            gameTimer.Start();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateCachedBackground();

            if (bottomPipes != null)
            {
                for (int i = 0; i < bottomPipes.Length; i++)
                {
                    if (bottomPipes[i] != null && bottomPipes[i].Width > 0)
                    {
                        bottomPipes[i].Height = this.ClientSize.Height - bottomPipes[i].Top;
                    }
                }
            }
            this.Invalidate();
        }

        private void DrawPipeClean(Graphics g, Image img, Rectangle destRect, bool isTopPipe)
        {
            if (img == null || destRect.Width <= 0 || destRect.Height <= 0) return;

            int srcCapH = Math.Max(10, img.Height / 4);
            int destCapH = Math.Min(destRect.Height, (int)(destRect.Width * 0.45));

            if (isTopPipe)
            {
                Rectangle srcBody = new Rectangle(0, 0, img.Width, img.Height - srcCapH);
                Rectangle destBody = new Rectangle(destRect.X, destRect.Y, destRect.Width, Math.Max(0, destRect.Height - destCapH));
                if (destBody.Height > 0) g.DrawImage(img, destBody, srcBody, GraphicsUnit.Pixel);

                Rectangle srcCap = new Rectangle(0, img.Height - srcCapH, img.Width, srcCapH);
                Rectangle destCap = new Rectangle(destRect.X, destRect.Bottom - destCapH, destRect.Width, destCapH);
                g.DrawImage(img, destCap, srcCap, GraphicsUnit.Pixel);
            }
            else
            {
                Rectangle srcCap = new Rectangle(0, 0, img.Width, srcCapH);
                Rectangle destCap = new Rectangle(destRect.X, destRect.Y, destRect.Width, destCapH);
                g.DrawImage(img, destCap, srcCap, GraphicsUnit.Pixel);

                Rectangle srcBody = new Rectangle(0, srcCapH, img.Width, img.Height - srcCapH);
                Rectangle destBody = new Rectangle(destRect.X, destRect.Y + destCapH, destRect.Width, Math.Max(0, destRect.Height - destCapH));
                if (destBody.Height > 0) g.DrawImage(img, destBody, srcBody, GraphicsUnit.Pixel);
            }
        }

        // Рисует птичку с учётом угла наклона
        private void DrawBirdRotated(Graphics g)
        {
            if (picBird == null || picBird.Image == null) return;

            GraphicsState state = g.Save();

            float centerX = picBird.Left + picBird.Width / 2f;
            float centerY = picBird.Top + picBird.Height / 2f;

            g.TranslateTransform(centerX, centerY);
            g.RotateTransform(rotationAngle);
            g.TranslateTransform(-centerX, -centerY);

            // Убрали резкий ScaleTransform — он давал визуальный дёрг.
            // Вместо этого — лёгкое вертикальное смещение при взмахе.
            float flapOffset = wingFlapCounter > 0 && wingFlapCounter % 2 == 0 ? -1f : 0f;
            Rectangle drawRect = new Rectangle(
                picBird.Left,
                picBird.Top + (int)flapOffset,
                picBird.Width,
                picBird.Height
            );

            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(picBird.Image, drawRect);

            g.Restore(state);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            // 1. Фон
            if (cachedBackground != null)
            {
                g.DrawImageUnscaled(cachedBackground, 0, 0);
            }

            // 2. Трубы
            if (topPipes != null)
            {
                for (int k = 0; k < topPipes.Length; k++)
                {
                    if (topPipes[k] != null && topPipes[k].Width > 0)
                    {
                        DrawPipeClean(g, Properties.Resources.Top, topPipes[k].Bounds, true);
                        DrawPipeClean(g, bottomPipeFlipped, bottomPipes[k].Bounds, false);
                    }
                }
            }

            // 3. Птичка с наклоном
            DrawBirdRotated(g);

            // 4. Счёт и рекорд
            DrawPixelArtText(g, "СЧЁТ: " + score, 20, 18, 2, Color.FromArgb(255, 220, 215), Color.FromArgb(255, 15, 15));
            DrawPixelArtText(g, "РЕКОРД: " + SessionBestScore, 20, 56, 2, Color.FromArgb(255, 105, 95), Color.FromArgb(220, 0, 10));
        }

        private void DrawPixelArtText(Graphics g, string text, int x, int y, int pixelScale, Color mainColor, Color glowColor)
        {
            int pad = 8;
            using (Font tinyFont = new Font("Consolas", 10, FontStyle.Bold))
            using (Bitmap tempBmp = new Bitmap(240 + pad * 2, 24 + pad * 2))
            using (Graphics tg = Graphics.FromImage(tempBmp))
            {
                tg.Clear(Color.Transparent);
                tg.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;

                for (int ox = -4; ox <= 4; ox++)
                {
                    for (int oy = -4; oy <= 4; oy++)
                    {
                        double dist = Math.Sqrt(ox * ox + oy * oy);
                        if (dist > 4.2 || dist < 1.5) continue;

                        int alpha = dist <= 2.3 ? 95 : (dist <= 3.3 ? 50 : 22);
                        using (SolidBrush glowBrush = new SolidBrush(Color.FromArgb(alpha, glowColor)))
                        {
                            tg.DrawString(text, tinyFont, glowBrush, pad + ox, pad + oy);
                        }
                    }
                }

                using (SolidBrush outlineBrush = new SolidBrush(Color.FromArgb(22, 3, 6)))
                {
                    for (int ox = -1; ox <= 1; ox++)
                    {
                        for (int oy = -1; oy <= 1; oy++)
                        {
                            if (ox != 0 || oy != 0)
                                tg.DrawString(text, tinyFont, outlineBrush, pad + ox, pad + oy);
                        }
                    }
                }

                using (SolidBrush textBrush = new SolidBrush(mainColor))
                {
                    tg.DrawString(text, tinyFont, textBrush, pad, pad);
                }

                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(
                    tempBmp,
                    x - pad * pixelScale,
                    y - pad * pixelScale,
                    tempBmp.Width * pixelScale,
                    tempBmp.Height * pixelScale
                );
            }
        }

        private void ShowGameOver()
        {
            gameTimer.Stop();
            MusicManager.PlayDeath();
            GoToMainMenu = false;
            GoToLevels = false;

            using (GameOver gameOverScreen = new GameOver())
            {
                this.Hide();
                DialogResult result = gameOverScreen.ShowDialog();

                if (result == DialogResult.Retry)
                {
                    MusicManager.StopMusic();
                    this.Show();
                    ResetGame();
                }
                else if (result == DialogResult.Cancel)
                {
                    GoToMainMenu = true;
                    this.Close();
                }
                else
                {
                    GoToMainMenu = false;
                    this.Close();
                }
            }
        }
    }
}




