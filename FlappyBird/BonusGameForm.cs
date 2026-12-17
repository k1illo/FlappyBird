using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class BonusGameForm : Form
    {
        // Настройки бонусного уровня
        private int bonusTimeSeconds = 45; // Длительность раунда (45 сек)
        private int timeTicks = 0;
        private int coinBonusPoints = 20;  // Каждая монетка даёт +20 очков

        // Волна из 5 монеток в каждом проёме
        private PictureBox[] bonusCoins = new PictureBox[5];
        private bool[] coinActive = new bool[5];

        private Random rand = new Random();

        public bool GoToMainMenu { get; private set; } = false;
        public bool GoToLevels { get; private set; } = false;

        Image bgSourceImage;
        Bitmap cachedBackground;
        Image goldenOrangeTopPipe;
        Image goldenOrangeBottomPipe;

        int pipeSpeed = 6;
        int lastTopHeight = 200;
        int gravity = 1;
        int jumpForce = -13;
        int velocity = 0;

        int score = 0;
        public int SessionBestScore { get; set; } = 0;

        PictureBox[] topPipes = new PictureBox[2];
        PictureBox[] bottomPipes = new PictureBox[2];
        bool[] pipeScored = new bool[2];

        int pipeWidth = 180;
        int pipeGap = 185; // Комфортный зазор для сбора цепочек монет
        int pipeSpacing = 450;

        public BonusGameForm(int bestScore = 0)
        {
            InitializeComponent();

            // Учитываем настройки фоновой музыки из GameSettings
            if (GameSettings.GameMusicEnabled)
                MusicManager.PlayMenuMusic();
            else
                MusicManager.StopMusic();

            SessionBestScore = bestScore;

            // Создаём пул из 5 монет
            for (int m = 0; m < bonusCoins.Length; m++)
            {
                bonusCoins[m] = new PictureBox
                {
                    Size = new Size(60, 60),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.Transparent,
                    Image = Properties.Resources.coin,
                    Visible = false
                };
                this.Controls.Add(bonusCoins[m]);
                bonusCoins[m].BringToFront();
            }

            // Забираем фон, который вы установили в дизайнере формы, и кэшируем его без мерцания
            bgSourceImage = this.BackgroundImage;
            this.BackgroundImage = null;

            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ClientSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Скрываем стандартную отрисовку контролов (птичка и трубы рисуются плавно в OnPaint)
            foreach (Control c in this.Controls)
            {
                if (Array.IndexOf(bonusCoins, c) == -1)
                    c.Visible = false;
            }

            // Программно перекрашиваем ваши стандартные колонны в золотисто-оранжевый цвет
            goldenOrangeTopPipe = TintToGoldenOrange(Properties.Resources.Top);
            Image flippedPipe = (Image)Properties.Resources.Top.Clone();
            flippedPipe.RotateFlip(RotateFlipType.RotateNoneFlipY);
            goldenOrangeBottomPipe = TintToGoldenOrange(flippedPipe);

            gameTimer.Tick -= gameTimer_Tick;
            gameTimer.Tick += gameTimer_Tick;
            gameTimer.Interval = 20;
            gameTimer.Start();

            this.MouseDown -= BonusGameForm_MouseDown;
            this.MouseDown += BonusGameForm_MouseDown;

            UpdateCachedBackground();
            ResetGame();
        }

        // Перекраска колонн в насыщенный золотисто-оранжевый оттенок
        private Bitmap TintToGoldenOrange(Image source)
        {
            Bitmap bmp = new Bitmap(source.Width, source.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                ColorMatrix cm = new ColorMatrix(new float[][]
                {
                    new float[] {1.45f, 0.65f, 0.05f, 0, 0},
                    new float[] {0.50f, 1.05f, 0.05f, 0, 0},
                    new float[] {0.20f, 0.15f, 0.25f, 0, 0},
                    new float[] {0,     0,     0,     1, 0},
                    new float[] {0.12f, 0.05f, 0,     0, 1}
                });
                using (ImageAttributes ia = new ImageAttributes())
                {
                    ia.SetColorMatrix(cm);
                    g.DrawImage(source, new Rectangle(0, 0, bmp.Width, bmp.Height),
                                0, 0, source.Width, source.Height, GraphicsUnit.Pixel, ia);
                }
            }
            return bmp;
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

        private void SpawnPipePair(int index, int startX)
        {
            if (topPipes[index] == null) topPipes[index] = new PictureBox();
            if (bottomPipes[index] == null) bottomPipes[index] = new PictureBox();

            int margin = 75;
            int maxTopHeight = this.ClientSize.Height - pipeGap - margin;
            int maxStep = 140;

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

            // Спавним волну из 5 монет в проёме
            SpawnCoinWave(startX + pipeWidth / 2, topHeight + pipeGap / 2);
        }

        private void SpawnCoinWave(int centerX, int centerY)
        {
            for (int m = 0; m < bonusCoins.Length; m++)
            {
                if (!coinActive[m])
                {
                    coinActive[m] = true;
                    bonusCoins[m].Visible = true;
                    int offsetX = (m - 2) * 58;
                    int offsetY = (int)(Math.Sin((m - 2) * 0.8) * 35);

                    bonusCoins[m].Left = centerX + offsetX - bonusCoins[m].Width / 2;
                    bonusCoins[m].Top = Math.Max(40, Math.Min(this.ClientSize.Height - 90, centerY + offsetY - bonusCoins[m].Height / 2));
                    bonusCoins[m].BringToFront();
                }
            }
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // 1. Обратный отсчёт бонусного времени (45 сек)
            timeTicks++;
            if (timeTicks >= 50)
            {
                timeTicks = 0;
                bonusTimeSeconds--;
                if (bonusTimeSeconds <= 0)
                {
                    ShowGameOver();
                    return;
                }
            }

            // 2. Физика птички
            velocity += gravity;
            if (velocity > 12) velocity = 12;
            picBird.Top += velocity;

            if (picBird.Top < 0)
            {
                picBird.Top = 0;
                velocity = 0;
            }

            Rectangle birdHitbox = new Rectangle(
                picBird.Left + 25,
                picBird.Top + 10,
                picBird.Width - 36,
                picBird.Height - 20
            );

            int birdCenterX = picBird.Left + (picBird.Width / 2);
            int birdCenterY = picBird.Top + (picBird.Height / 2);

            // 3. Движение колонн
            for (int i = 0; i < topPipes.Length; i++)
            {
                if (topPipes[i] == null) continue;

                topPipes[i].Left -= pipeSpeed;
                bottomPipes[i].Left -= pipeSpeed;

                if (!pipeScored[i] && topPipes[i].Right < birdCenterX)
                {
                    score += 2;
                    pipeScored[i] = true;
                    if (score > SessionBestScore) SessionBestScore = score;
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
                }

                Rectangle topHitbox = Rectangle.Inflate(topPipes[i].Bounds, -12, -4);
                Rectangle bottomHitbox = Rectangle.Inflate(bottomPipes[i].Bounds, -12, -4);

                if (birdHitbox.IntersectsWith(topHitbox) || birdHitbox.IntersectsWith(bottomHitbox))
                {
                    ShowGameOver();
                    return;
                }
            }

            // 4. Движение, магнит и сбор монет (+20 очков)
            for (int m = 0; m < bonusCoins.Length; m++)
            {
                if (!coinActive[m]) continue;

                bonusCoins[m].Left -= pipeSpeed;

                // Эффект магнита: монетки притягиваются к птичке в радиусе 130px
                int coinCenterX = bonusCoins[m].Left + bonusCoins[m].Width / 2;
                int coinCenterY = bonusCoins[m].Top + bonusCoins[m].Height / 2;
                double dist = Math.Sqrt(Math.Pow(birdCenterX - coinCenterX, 2) + Math.Pow(birdCenterY - coinCenterY, 2));

                if (dist < 130)
                {
                    bonusCoins[m].Left += (birdCenterX - coinCenterX) / 5;
                    bonusCoins[m].Top += (birdCenterY - coinCenterY) / 5;
                }

                if (birdHitbox.IntersectsWith(bonusCoins[m].Bounds))
                {
                    MusicManager.PlayCoin();
                    score += coinBonusPoints;
                    if (score > SessionBestScore) SessionBestScore = score;

                    coinActive[m] = false;
                    bonusCoins[m].Visible = false;
                }
                else if (bonusCoins[m].Right < 0)
                {
                    coinActive[m] = false;
                    bonusCoins[m].Visible = false;
                }
            }

            // 5. Падение за нижний край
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
                velocity = jumpForce;
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void BonusGameForm_MouseDown(object sender, MouseEventArgs e)
        {
            MusicManager.PlayJump();
            velocity = jumpForce;
        }

        private void ResetGame()
        {
            score = 0;
            velocity = 0;
            bonusTimeSeconds = 45;
            timeTicks = 0;

            gravity = GameSettings.Gravity;
            jumpForce = -GameSettings.JumpForce;
            pipeSpeed = Math.Max(3, 6 + GameSettings.PlayerSpeedBonus);

            for (int m = 0; m < bonusCoins.Length; m++)
            {
                coinActive[m] = false;
                bonusCoins[m].Visible = false;
            }

            picBird.Location = new Point((int)(this.ClientSize.Width * 0.12), this.ClientSize.Height / 2);

            SpawnPipePair(0, this.ClientSize.Width + 50);
            SpawnPipePair(1, this.ClientSize.Width + 50 + pipeSpacing);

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

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            // 1. Ваш фон с формы
            if (cachedBackground != null)
            {
                g.DrawImageUnscaled(cachedBackground, 0, 0);
            }

            // 2. Золотисто-оранжевые колонны
            if (topPipes != null)
            {
                for (int k = 0; k < topPipes.Length; k++)
                {
                    if (topPipes[k] != null && topPipes[k].Width > 0)
                    {
                        DrawPipeClean(g, goldenOrangeTopPipe, topPipes[k].Bounds, true);
                        DrawPipeClean(g, goldenOrangeBottomPipe, bottomPipes[k].Bounds, false);
                    }
                }
            }

            // 3. Ваша птичка с формы (picBird)
            if (picBird != null && picBird.Image != null)
            {
                g.DrawImage(picBird.Image, picBird.Bounds);
            }

            // 4. Пиксельный HUD бонусного уровня
            DrawPixelArtText(g, "БОНУС: " + score, 20, 18, 2, Color.FromArgb(255, 245, 170), Color.FromArgb(255, 140, 0));
            DrawPixelArtText(g, "РЕКОРД: " + SessionBestScore, 20, 56, 2, Color.FromArgb(255, 210, 90), Color.FromArgb(230, 100, 0));
            DrawPixelArtText(g, "ВРЕМЯ: " + bonusTimeSeconds + "с", 740, 18, 2, Color.FromArgb(255, 255, 255), Color.FromArgb(255, 60, 0));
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
                    if (GameSettings.GameMusicEnabled)
                        MusicManager.PlayMenuMusic();
                    else
                        MusicManager.StopMusic();

                    this.Show();
                    ResetGame();
                }
                else
                {
                    GoToMainMenu = true;
                    MusicManager.PlayMenuMusic();
                    this.Close();
                }
            }
        }
    }
}


