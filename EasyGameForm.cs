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
    public partial class picBackground : Form
    {
        private PictureBox coinBox = new PictureBox();
        private Random coinRandom = new Random();
        private bool isCoinActive = false;

        // НАСТРОЙКИ СЛОЖНОСТИ (меняйте эти 2 числа для каждого уровня):
        // Для ЛЕГКОГО уровня (EasyGameForm):
        private int coinSpawnChance = 35; // Шанс появления в % (редко — 35%)
        private int coinBonusPoints = 5;  // Сколько очков даёт (+5)
        private bool startedFromLevels;
        public bool GoToMainMenu { get; private set; } = false;
        public bool GoToLevels { get; private set; } = false;
        Image bgSourceImage;
        Bitmap cachedBackground;
        Image bottomPipeFlipped;
        int pipeSpeed = 5;
        int lastTopHeight = 200;
        int gravity = 1;
        int jumpForce = -13;
        int velocity = 0;

        int score = 0;
        public int SessionBestScore { get; set; } = 0;

        // Настройки труб (две пары для непрерывного потока)
        PictureBox[] topPipes = new PictureBox[2];
        PictureBox[] bottomPipes = new PictureBox[2];
        bool[] pipeScored = new bool[2];

        int pipeWidth = 180;
        int pipeGap = 190;
        int pipeSpacing = 450;

        Random rand = new Random();

        public picBackground(int bestScore, bool fromLevels = false)
        {
            InitializeComponent();
            if (GameSettings.GameMusicEnabled)
                MusicManager.PlayMenuMusic();
            else
                MusicManager.StopMusic();
            coinBox.Size = new Size(75, 75); // Размер монетки
            coinBox.SizeMode = PictureBoxSizeMode.StretchImage;
            coinBox.BackColor = Color.Transparent;
            coinBox.Image = Properties.Resources.coin; // Ваша картинка из Resources (или замените на coinBox.BackColor = Color.Gold;)
            coinBox.Visible = false;
            this.Controls.Add(coinBox);
            coinBox.BringToFront();
            SessionBestScore = bestScore;
            startedFromLevels = fromLevels;

            // 1. Забираем фон из формы и отключаем стандартную отрисовку BackgroundImage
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

            foreach (Control c in this.Controls)
            {
                c.Visible = false;
            }

            gameTimer.Tick -= gameTimer_Tick;
            gameTimer.Tick += gameTimer_Tick;
            gameTimer.Interval = 20;
            gameTimer.Start();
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
                // Для пиксель-арт графики убираем размытие по краям!
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                g.DrawImage(bgSourceImage, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
            }
        }

        private void CreatePipes()
        {
            for (int i = 0; i < 2; i++)
            {
                topPipes[i] = new PictureBox
                {
                    Image = Properties.Resources.Top,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.Transparent
                };

                bottomPipes[i] = new PictureBox
                {
                    Image = Properties.Resources.Bottom,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.Transparent
                };

                this.Controls.Add(topPipes[i]);
                this.Controls.Add(bottomPipes[i]);
            }

            // Выводим птичку и счётчики поверх труб
            picBird.BringToFront();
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
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // 1. Плавное падение птички с ограничением скорости
            velocity += gravity;
            if (velocity > 12) velocity = 12;
            picBird.Top += velocity;

            // 2. Мягкий потолок (птичка не разбивается о верхний край)
            if (picBird.Top < 0)
            {
                picBird.Top = 0;
                velocity = 0;
            }

            // 3. Компактный хитбокс птички (без прозрачных краёв и шлейфа)
            Rectangle birdHitbox = new Rectangle(
                picBird.Left + 25,
                picBird.Top + 10,
                picBird.Width - 36,
                picBird.Height - 20
            );

            // Центр птички по горизонтали для точного начисления очков
            int birdCenterX = picBird.Left + (picBird.Width / 2);

            // 4. Движение колонн, начисление очков и проверка столкновений
            for (int i = 0; i < topPipes.Length; i++)
            {
                if (topPipes[i] == null) continue;

                topPipes[i].Left -= pipeSpeed;
                bottomPipes[i].Left -= pipeSpeed;

                // Начисление очков: когда правый край колонны прошёл за центр птички
                if (!pipeScored[i] && topPipes[i].Right < birdCenterX)
                {
                    score++;
                    pipeScored[i] = true;

                    if (score > SessionBestScore)
                    {
                        SessionBestScore = score;
                    }

                    // Плавное ускорение каждые 5 очков
                    if (score % 5 == 0)
                    {
                        pipeSpeed++;
                    }
                }

                // Перенос колонны в конец очереди, когда она ушла за левый край
                if (topPipes[i].Right < 0)
                {
                    int maxRightX = 0;
                    for (int j = 0; j < topPipes.Length; j++)
                    {
                        if (topPipes[j] != null && topPipes[j].Left > maxRightX)
                        {
                            maxRightX = topPipes[j].Left;
                        }
                    }

                    SpawnPipePair(i, maxRightX + pipeSpacing);

                    // --- ДОБАВЛЕНО: ПОЯВЛЕНИЕ МОНЕТКИ В ПРОЁМЕ МЕЖДУ ТРУБАМИ ---
                    if (!isCoinActive && coinRandom.Next(1, 101) <= coinSpawnChance)
                    {
                        isCoinActive = true;
                        coinBox.Visible = true;

                        // Ставим монетку по центру ширины новой трубы
                        coinBox.Left = topPipes[i].Left + (topPipes[i].Width / 2) - (coinBox.Width / 2);

                        // Ставим монетку ровно посередине зазора между верхней и нижней трубой
                        int gapCenter = (topPipes[i].Bottom + bottomPipes[i].Top) / 2;
                        coinBox.Top = gapCenter - (coinBox.Height / 2);

                        coinBox.BringToFront();
                    }
                }

                // Хитбоксы колонн с небольшим внутренним отступом
                Rectangle topHitbox = Rectangle.Inflate(topPipes[i].Bounds, -12, -4);
                Rectangle bottomHitbox = Rectangle.Inflate(bottomPipes[i].Bounds, -12, -4);

                if (birdHitbox.IntersectsWith(topHitbox) || birdHitbox.IntersectsWith(bottomHitbox))
                {
                    ShowGameOver();
                    return;
                }
            }

            // --- ЛОГИКА МОНЕТКИ ---
            if (isCoinActive)
            {
                coinBox.Left -= pipeSpeed;

                // Используем ваш компактный birdHitbox, чтобы сбор срабатывал точно по птичке
                if (birdHitbox.IntersectsWith(coinBox.Bounds))
                {
                    MusicManager.PlayCoin();
                    score += coinBonusPoints; // Добавляем 5, 10 или 15 очков

                    // Обновляем рекорд сессии, если с монеткой побили рекорд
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

            // 5. Проигрыш при падении за нижний край окна
            if (birdHitbox.Bottom >= this.ClientSize.Height)
            {
                ShowGameOver();
                return;
            }

            // 6. Перерисовываем весь кадр (фон, трубы, птичку и светящийся счёт)
            this.Invalidate();
        }

        // Прыжок по пробелу или стрелке вверх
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

        // Прыжок по клику мышкой по экрану
        private void picBackground_MouseDown(object sender, MouseEventArgs e)
        {
            velocity = jumpForce;
        }


        private void ResetGame()
        {
            gravity = GameSettings.Gravity;
            jumpForce = -GameSettings.JumpForce;
            pipeSpeed = Math.Max(2, 5 + GameSettings.PlayerSpeedBonus);
            score = 0;
            velocity = 0;
            pipeSpeed = Math.Max(5, this.ClientSize.Width / 220); // Скорость подстраивается под ширину экрана

            picBird.Location = new Point((int)(this.ClientSize.Width * 0.12), this.ClientSize.Height / 2);

            int dynamicSpacing = (int)(this.ClientSize.Width * 0.72);
            SpawnPipePair(0, this.ClientSize.Width + 50);
            SpawnPipePair(1, this.ClientSize.Width + 50 + dynamicSpacing);
            isCoinActive = false;
            coinBox.Visible = false;

            gameTimer.Start();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateCachedBackground(); // Перестраиваем кэш фона под новый размер окна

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

            // Высота ободка (крышки) в исходной картинке (примерно 25% от её высоты)
            int srcCapH = Math.Max(10, img.Height / 4);
            // Высота ободка на экране пропорциональна ширине трубы (чтобы не вытягивался!)
            int destCapH = Math.Min(destRect.Height, (int)(destRect.Width * 0.45));

            if (isTopPipe)
            {
                // 1. Рисуем ствол верхней трубы (тянется от потолка до ободка)
                Rectangle srcBody = new Rectangle(0, 0, img.Width, img.Height - srcCapH);
                Rectangle destBody = new Rectangle(destRect.X, destRect.Y, destRect.Width, Math.Max(0, destRect.Height - destCapH));
                if (destBody.Height > 0) g.DrawImage(img, destBody, srcBody, GraphicsUnit.Pixel);

                // 2. Рисуем нерастянутый ободок внизу верхней трубы
                Rectangle srcCap = new Rectangle(0, img.Height - srcCapH, img.Width, srcCapH);
                Rectangle destCap = new Rectangle(destRect.X, destRect.Bottom - destCapH, destRect.Width, destCapH);
                g.DrawImage(img, destCap, srcCap, GraphicsUnit.Pixel);
            }
            else
            {
                // 1. Рисуем нерастянутый ободок наверху нижней трубы
                Rectangle srcCap = new Rectangle(0, 0, img.Width, srcCapH);
                Rectangle destCap = new Rectangle(destRect.X, destRect.Y, destRect.Width, destCapH);
                g.DrawImage(img, destCap, srcCap, GraphicsUnit.Pixel);

                // 2. Рисуем ствол нижней трубы (тянется от ободка до самого низа экрана)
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

            // 1. Фон
            if (cachedBackground != null)
            {
                g.DrawImageUnscaled(cachedBackground, 0, 0);
            }

            // 2. Колонны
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

            // 3. Птичка
            if (picBird != null && picBird.Image != null)
            {
                g.DrawImage(picBird.Image, picBird.Bounds);
            }

            // 4. Крупнопиксельный текст счёта и рекорда в стиле фона
            // Внутри OnPaint (пункт 4):
            DrawPixelArtText(g, "СЧЁТ: " + score, 20, 18, 2, Color.FromArgb(255, 220, 215), Color.FromArgb(255, 15, 15));
            DrawPixelArtText(g, "РЕКОРД: " + SessionBestScore, 20, 56, 2, Color.FromArgb(255, 105, 95), Color.FromArgb(220, 0, 10));


        }

        private void DrawPixelArtText(Graphics g, string text, int x, int y, int pixelScale, Color mainColor, Color glowColor)
        {
            int pad = 8; // Запас по краям, чтобы свечение не обрезалось
            using (Font tinyFont = new Font("Consolas", 10, FontStyle.Bold))
            using (Bitmap tempBmp = new Bitmap(240 + pad * 2, 24 + pad * 2))
            using (Graphics tg = Graphics.FromImage(tempBmp))
            {
                tg.Clear(Color.Transparent);
                tg.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;

                // 1. Мягкий радиальный пиксельный ореол (3 слоя затухания по кругу)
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

                // 2. Чёткая тёмная 1px обводка, чтобы буквы не сливались со свечением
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

                // 3. Яркая сердцевина букв
                using (SolidBrush textBrush = new SolidBrush(mainColor))
                {
                    tg.DrawString(text, tinyFont, textBrush, pad, pad);
                }

                // 4. Выводим на экран крупными пикселями без размытия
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
                    // MAIN MENU -> ставим флаг для возврата в главное меню
                    GoToMainMenu = true;
                    this.Close();
                }
                else
                {
                    // EXIT -> просто закрываемся обратно в SelectLevel
                    GoToMainMenu = false;
                    this.Close();
                }
            }

        }

        private void picBird_Click(object sender, EventArgs e)
        {

        }
    }
}





