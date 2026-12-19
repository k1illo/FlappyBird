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

namespace FlappyBird
{
    public partial class HardGameForm : Form
    {
        private PictureBox coinBox = new PictureBox();
        private Random coinRandom = new Random();
        private bool isCoinActive = false;

        // НАСТРОЙКИ МОНЕТОК (Тяжёлый уровень: часто, +15 очков)
        private int coinSpawnChance = 85;
        private int coinBonusPoints = 15;

        private bool startedFromLevels;
        public bool GoToMainMenu { get; private set; } = false;
        public bool GoToLevels { get; private set; } = false;

        Image bgSourceImage;
        Bitmap cachedBackground;
        Image bottomPipeFlipped;

        // Хардкорные параметры скорости и физики
        int basePipeSpeed = 9;
        int speedWaveTick = 0;
        int lastTopHeight = 200;
        int gravity = 1;
        int jumpForce = -12;
        int velocity = 0;

        int score = 0;
        public int SessionBestScore { get; set; } = 0;

        PictureBox[] topPipes = new PictureBox[3];
        PictureBox[] bottomPipes = new PictureBox[3];
        int[] pipeVerticalDir = new int[3]; // Быстрое вертикальное движение всех колонн
        bool[] pipeScored = new bool[3];

        int pipeWidth = 170;
        int pipeGap = 132;     // Узкий коридор (постепенно сужается до 112!)
        int pipeSpacing = 335; // Очень плотный поток колонн

        Random rand = new Random();

        public HardGameForm(int bestScore = 0, bool fromLevels = false)
        {
            InitializeComponent();
            if (GameSettings.GameMusicEnabled)
                MusicManager.PlayMenuMusic();
            else
                MusicManager.StopMusic();

            coinBox.Size = new Size(65, 65);
            coinBox.SizeMode = PictureBoxSizeMode.StretchImage;
            coinBox.BackColor = Color.Transparent;
            coinBox.Image = Properties.Resources.coin;
            coinBox.Visible = false;
            this.Controls.Add(coinBox);
            coinBox.BringToFront();

            SessionBestScore = bestScore;
            startedFromLevels = fromLevels;

            bgSourceImage = Properties.Resources.Level_HARD;
            this.BackgroundImage = null;

            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ClientSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            foreach (Control c in this.Controls)
            {
                if (c != coinBox) c.Visible = false;
            }

            if (picBird != null)
            {
                picBird.Image = Properties.Resources.BIRD;
            }

            gameTimer.Tick -= gameTimer_Tick;
            gameTimer.Tick += gameTimer_Tick;
            gameTimer.Interval = 20;
            gameTimer.Start();

            bottomPipeFlipped = (Image)Properties.Resources.Top.Clone();
            bottomPipeFlipped.RotateFlip(RotateFlipType.RotateNoneFlipY);

            this.MouseDown -= HardGameForm_MouseDown;
            this.MouseDown += HardGameForm_MouseDown;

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

        private void SpawnPipePair(int index, int startX)
        {
            if (topPipes[index] == null) topPipes[index] = new PictureBox();
            if (bottomPipes[index] == null) bottomPipes[index] = new PictureBox();

            int margin = 55;
            int maxTopHeight = this.ClientSize.Height - pipeGap - margin;
            int maxStep = 240; // Экстремальные перепады высоты между колоннами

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

            // Все колонны активно двигаются вверх или вниз со скоростью 3 px/тик
            pipeVerticalDir[index] = rand.Next(0, 2) == 0 ? 3 : -3;
            pipeScored[index] = false;
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // 1. Агрессивные рывки скорости волнами
            speedWaveTick++;
            double wave = Math.Sin(speedWaveTick * 0.09);
            int effectiveSpeed = basePipeSpeed + (wave > 0.15 ? 2 : 0);

            // 2. Тяжёлая, быстрая физика падения птички
            velocity += gravity;
            if (velocity > 15) velocity = 15;
            picBird.Top += velocity;

            if (picBird.Top < 0)
            {
                picBird.Top = 0;
                velocity = 0;
            }

            Rectangle birdHitbox = new Rectangle(
                picBird.Left + 24,
                picBird.Top + 9,
                picBird.Width - 34,
                picBird.Height - 18
            );

            int birdCenterX = picBird.Left + (picBird.Width / 2);

            // 3. Быстрое движение колонн (влево + вверх-вниз), сужение проёма и столкновения
            for (int i = 0; i < topPipes.Length; i++)
            {
                if (topPipes[i] == null) continue;

                topPipes[i].Left -= effectiveSpeed;
                bottomPipes[i].Left -= effectiveSpeed;

                int nextTopHeight = topPipes[i].Height + pipeVerticalDir[i];
                if (nextTopHeight < 45 || nextTopHeight + pipeGap > this.ClientSize.Height - 45)
                {
                    pipeVerticalDir[i] = -pipeVerticalDir[i];
                }
                else
                {
                    topPipes[i].Height = nextTopHeight;
                    bottomPipes[i].Top = nextTopHeight + pipeGap;
                    bottomPipes[i].Height = this.ClientSize.Height - bottomPipes[i].Top;
                }

                if (!pipeScored[i] && topPipes[i].Right < birdCenterX)
                {
                    score++;
                    pipeScored[i] = true;

                    if (score > SessionBestScore)
                        SessionBestScore = score;

                    // Ускорение каждые 2 очка
                    if (score % 2 == 0)
                        basePipeSpeed++;

                    // Каждые 5 очков проём становится ещё на 3 пикселя уже (до минимума 112)
                    if (score % 5 == 0 && pipeGap > 112)
                        pipeGap -= 3;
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

                Rectangle topHitbox = Rectangle.Inflate(topPipes[i].Bounds, -10, -3);
                Rectangle bottomHitbox = Rectangle.Inflate(bottomPipes[i].Bounds, -10, -3);

                if (birdHitbox.IntersectsWith(topHitbox) || birdHitbox.IntersectsWith(bottomHitbox))
                {
                    ShowGameOver();
                    return;
                }
            }

            // 4. Монетка (+15 очков)
            if (isCoinActive)
            {
                coinBox.Left -= effectiveSpeed;

                if (birdHitbox.IntersectsWith(coinBox.Bounds))
                {
                    MusicManager.PlayCoin();
                    score += coinBonusPoints;

                    if (score > SessionBestScore)
                        SessionBestScore = score;

                    isCoinActive = false;
                    coinBox.Visible = false;
                }
                else if (coinBox.Right < 0)
                {
                    isCoinActive = false;
                    coinBox.Visible = false;
                }
            }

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

        private void HardGameForm_MouseDown(object sender, MouseEventArgs e)
        {
            MusicManager.PlayJump();
            velocity = jumpForce;
        }

        private void ResetGame()
        {
            gravity = GameSettings.Gravity;
            jumpForce = -GameSettings.JumpForce;
            basePipeSpeed = Math.Max(4, 9 + GameSettings.PlayerSpeedBonus);
            score = 0;
            velocity = 0;
            speedWaveTick = 0;
            basePipeSpeed = 9;
            pipeGap = 132; // Возвращаем исходный зазор при рестарте

            picBird.Location = new Point((int)(this.ClientSize.Width * 0.12), this.ClientSize.Height / 2);

            SpawnPipePair(0, this.ClientSize.Width + 50);
            SpawnPipePair(1, this.ClientSize.Width + 50 + pipeSpacing);
            SpawnPipePair(2, this.ClientSize.Width + 50 + pipeSpacing * 2);

            isCoinActive = false;
            coinBox.Visible = false;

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

            if (cachedBackground != null)
            {
                g.DrawImageUnscaled(cachedBackground, 0, 0);
            }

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

            if (picBird != null && picBird.Image != null)
            {
                g.DrawImage(picBird.Image, picBird.Bounds);
            }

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
                    if (GameSettings.GameMusicEnabled)
                        MusicManager.PlayMenuMusic();
                    else
                        MusicManager.StopMusic();
                    this.Show();
                    ResetGame();
                }
                else if (result == DialogResult.Cancel)
                {
                    GoToMainMenu = true;
                    MusicManager.PlayMenuMusic();
                    this.Close();
                }
                else
                {
                    GoToMainMenu = false;
                    MusicManager.PlayMenuMusic();
                    this.Close();
                }
            }  
        }
    }
}
