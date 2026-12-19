using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlappyBird;

namespace Settings
{
    public partial class Settings : Form
    {
        // Точные центры всех 8 плашек по вертикали (выверены по скриншотам)
        private readonly int[] rowCenterY = { 167, 212, 256, 301, 345, 390, 435, 479 };

        // Сдвигаем левый край на 538 и увеличиваем ширину блока до 234 — ползунок становится шире и встаёт строго по центру плашки
        private readonly int controlX = 538;
        private readonly int controlW = 234;
        private readonly int rowH = 34;

        // Зоны нижних кнопок "СБРОСИТЬ" и "НАЗАД"
        private Rectangle resetBtnRect = new Rectangle(215, 515, 265, 50);
        private Rectangle backBtnRect = new Rectangle(520, 515, 265, 50);

        private int draggingSliderIndex = -1;

        public Settings()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;

            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ClientSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            foreach (Control c in this.Controls) c.Visible = false;

            this.MouseDown += Settings_MouseDown;
            this.MouseMove += Settings_MouseMove;
            this.MouseUp += (s, e) => draggingSliderIndex = -1;
        }

        private void Settings_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            if (resetBtnRect.Contains(e.Location))
            {
                GameSettings.ResetToDefaults();
                MusicManager.PlayMenuMusic();
                ApplyScreenMode();
                this.Invalidate();
                return;
            }
            if (backBtnRect.Contains(e.Location))
            {
                this.Close();
                return;
            }

            for (int i = 0; i < rowCenterY.Length; i++)
            {
                Rectangle zone = new Rectangle(controlX - 25, rowCenterY[i] - rowH / 2, controlW + 75, rowH);
                if (zone.Contains(e.Location))
                {
                    if (i == 0 || i == 4 || i == 5 || i == 6)
                    {
                        draggingSliderIndex = i;
                        UpdateSliderValueFromMouse(i, e.X);
                    }
                    else
                    {
                        ToggleSetting(i);
                    }
                    this.Invalidate();
                    return;
                }
            }
        }

        private void Settings_MouseMove(object sender, MouseEventArgs e)
        {
            if (draggingSliderIndex != -1)
            {
                UpdateSliderValueFromMouse(draggingSliderIndex, e.X);
                this.Invalidate();
                return;
            }

            bool isHover = resetBtnRect.Contains(e.Location) || backBtnRect.Contains(e.Location);
            if (!isHover)
            {
                for (int i = 0; i < rowCenterY.Length; i++)
                {
                    Rectangle zone = new Rectangle(controlX - 25, rowCenterY[i] - rowH / 2, controlW + 75, rowH);
                    if (zone.Contains(e.Location))
                    {
                        isHover = true;
                        break;
                    }
                }
            }
            this.Cursor = isHover ? Cursors.Hand : Cursors.Default;
        }

        private void UpdateSliderValueFromMouse(int rowIndex, int mouseX)
        {
            int trackW = controlW - 74; // Широкая дорожка 160px
            float ratio = Math.Max(0f, Math.Min(1f, (mouseX - controlX) / (float)trackW));

            switch (rowIndex)
            {
                case 0:
                    GameSettings.Volume = (int)Math.Round(ratio * 100);
                    MusicManager.ApplyVolume();
                    break;
                case 4:
                    GameSettings.JumpForce = 8 + (int)Math.Round(ratio * 12);
                    break;
                case 5:
                    GameSettings.Gravity = 1 + (int)Math.Round(ratio * 2);
                    break;
                case 6:
                    GameSettings.PlayerSpeedBonus = -2 + (int)Math.Round(ratio * 7);
                    break;
            }
        }

        private void ToggleSetting(int rowIndex)
        {
            switch (rowIndex)
            {
                case 1:
                    GameSettings.JumpSoundEnabled = !GameSettings.JumpSoundEnabled;
                    break;
                case 2:
                    GameSettings.MenuMusicEnabled = !GameSettings.MenuMusicEnabled;
                    if (GameSettings.MenuMusicEnabled) MusicManager.PlayMenuMusic();
                    else MusicManager.StopMusic();
                    break;
                case 3:
                    GameSettings.GameMusicEnabled = !GameSettings.GameMusicEnabled;
                    break;
            }
        }

        private void ApplyScreenMode()
        {
            if (GameSettings.IsFullScreen)
            {
                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.WindowState = FormWindowState.Normal;
                this.ClientSize = new Size(1000, 600);
                this.CenterToScreen();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            DrawPixelSlider(g, rowCenterY[0], GameSettings.Volume, 0, 100, GameSettings.Volume + "%");
            DrawPixelToggleText(g, rowCenterY[1], GameSettings.JumpSoundEnabled ? "ВКЛ" : "ВЫКЛ");
            DrawPixelToggleText(g, rowCenterY[2], GameSettings.MenuMusicEnabled ? "ВКЛ" : "ВЫКЛ");
            DrawPixelToggleText(g, rowCenterY[3], GameSettings.GameMusicEnabled ? "ВКЛ" : "ВЫКЛ");
            DrawPixelSlider(g, rowCenterY[4], GameSettings.JumpForce, 8, 20, GameSettings.JumpForce.ToString());
            DrawPixelSlider(g, rowCenterY[5], GameSettings.Gravity, 1, 3, GameSettings.Gravity.ToString());
            DrawPixelSlider(g, rowCenterY[6], GameSettings.PlayerSpeedBonus, -2, 5, (GameSettings.PlayerSpeedBonus > 0 ? "+" : "") + GameSettings.PlayerSpeedBonus);
            DrawPixelToggleText(g, rowCenterY[7], GameSettings.IsFullScreen ? "ПОЛНЫЙ" : "ОКОННЫЙ");
        }
        private void DrawPixelToggleText(Graphics g, int centerY, string text)
        {
            DrawFirstVariantPixelText(g, text, 656, centerY, true);
        }

        private void DrawPixelSlider(Graphics g, int centerY, int val, int min, int max, string labelText)
        {
            int px = 2;
            int trackW = controlW - 74; // Широкая дорожка 160px строго по центру плашки
            int trackH = 12;
            int trackX = controlX;
            int trackY = centerY - trackH / 2;

            float ratio = (val - min) / (float)(max - min);
            int fillW = ((int)(trackW * ratio) / px) * px;

            using (SolidBrush darkBg = new SolidBrush(Color.FromArgb(24, 4, 8)))
            using (SolidBrush borderRed = new SolidBrush(Color.FromArgb(225, 20, 30)))
            using (SolidBrush fillRed = new SolidBrush(Color.FromArgb(255, 35, 45)))
            using (SolidBrush highlightRed = new SolidBrush(Color.FromArgb(255, 110, 110)))
            {
                g.FillRectangle(darkBg, trackX + px, trackY + px, trackW - px * 2, trackH - px * 2);

                g.FillRectangle(borderRed, trackX + px, trackY, trackW - px * 2, px);
                g.FillRectangle(borderRed, trackX + px, trackY + trackH - px, trackW - px * 2, px);
                g.FillRectangle(borderRed, trackX, trackY + px, px, trackH - px * 2);
                g.FillRectangle(borderRed, trackX + trackW - px, trackY + px, px, trackH - px * 2);

                if (fillW > px * 2)
                {
                    int innerW = Math.Min(trackW - px * 4, fillW - px * 2);
                    g.FillRectangle(fillRed, trackX + px * 2, trackY + px * 2, innerW, trackH - px * 4);
                    g.FillRectangle(highlightRed, trackX + px * 2, trackY + px * 2, innerW, px);
                }

                int knobSize = 16;
                int knobX = trackX + fillW - knobSize / 2;
                int knobY = centerY - knobSize / 2;

                g.FillRectangle(Brushes.Black, knobX - px, knobY - px, knobSize + px * 2, knobSize + px * 2);
                g.FillRectangle(borderRed, knobX, knobY, knobSize, knobSize);
                g.FillRectangle(Brushes.White, knobX + px * 2, knobY + px * 2, knobSize - px * 4, knobSize - px * 4);
            }

            // Подняли числа на 2px выше (centerY - 2), чтобы они стояли строго по центру строки
            DrawFirstVariantPixelText(g, labelText, trackX + trackW + 10, centerY - 2, false);
        }

        private void DrawFirstVariantPixelText(Graphics g, string text, int x, int yCenter, bool centerHorizontally)
        {
            int pixelScale = 2;
            int pad = 6;

            // Единый крупный шрифт 12f для и для слов (ВКЛ/ВЫКЛ/ОКОННЫЙ), и для цифр (50%/13/1/0)
            float fontSize = 12f;

            using (Font tinyFont = new Font("Consolas", fontSize, FontStyle.Bold))
            using (Bitmap tempBmp = new Bitmap(150 + pad * 2, 24 + pad * 2))
            using (Graphics tg = Graphics.FromImage(tempBmp))
            {
                tg.Clear(Color.Transparent);
                tg.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;

                StringFormat sf = StringFormat.GenericTypographic;
                SizeF textSz = tg.MeasureString(text, tinyFont, 1000, sf);

                float drawX = centerHorizontally ? (tempBmp.Width - textSz.Width) / 2f : pad;
                float drawY = (tempBmp.Height - textSz.Height) / 2f;

                using (SolidBrush glowBrush = new SolidBrush(Color.FromArgb(90, 230, 15, 25)))
                {
                    tg.DrawString(text, tinyFont, glowBrush, drawX - 1, drawY, sf);
                    tg.DrawString(text, tinyFont, glowBrush, drawX + 1, drawY, sf);
                    tg.DrawString(text, tinyFont, glowBrush, drawX, drawY - 1, sf);
                    tg.DrawString(text, tinyFont, glowBrush, drawX, drawY + 1, sf);
                }

                using (SolidBrush outlineBrush = new SolidBrush(Color.FromArgb(22, 3, 6)))
                {
                    for (int ox = -1; ox <= 1; ox++)
                    {
                        for (int oy = -1; oy <= 1; oy++)
                        {
                            if (ox != 0 || oy != 0)
                                tg.DrawString(text, tinyFont, outlineBrush, drawX + ox, drawY + oy, sf);
                        }
                    }
                }

                using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(255, 235, 235)))
                {
                    tg.DrawString(text, tinyFont, textBrush, drawX, drawY, sf);
                }

                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;

                int finalW = tempBmp.Width * pixelScale;
                int finalH = tempBmp.Height * pixelScale;
                int finalX = centerHorizontally ? (x - finalW / 2) : (x - pad * pixelScale);
                int finalY = yCenter - finalH / 2; // Убрали лишний сдвиг +2 вниз — теперь ВКЛ строго по центру

                g.DrawImage(tempBmp, finalX, finalY, finalW, finalH);
            }
        }
    }

}

