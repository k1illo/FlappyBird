using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class GameForm : Form
    {
        public int SessionBestScore { get; private set; }
        private readonly int _basePipeSpeed;

        private int pipeSpeed;
        private int gravity = 8;
        private int score = 0;
        private readonly Random rand = new Random();
        private void StartNewRound()
        {
            score = 0;
            gravity = 8;
            pipeSpeed = _basePipeSpeed;
            lblScore.Text = "Счёт: 0";

            picBird.Location = new Point(80, 200);
            ResetPipes(450);

            gameTimer.Interval = 20;
            gameTimer.Start();
        }
        private void ResetPipes(int startX)
        {
            int offset = rand.Next(-80, 80);
            picPipeBottom.Left = startX;
            picPipeTop.Left = startX;
            picPipeBottom.Top = 320 + offset;
            picPipeTop.Top = -120 + offset;
        }

        public GameForm(int speed, int currentBestScore)
        {
            InitializeComponent();
            _basePipeSpeed = speed;
            SessionBestScore = currentBestScore;

            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            StartNewRound();
        }

        private void GameOver()
        {
            gameTimer.Stop();

            if (score > SessionBestScore)
            {
                SessionBestScore = score;
            }

            DialogResult result = MessageBox.Show(
                $"Игра окончена! Ваш счёт: {score}\n\nСыграть ещё раз?",
                "Game Over",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                StartNewRound();
            }
            else
            {
                this.Close();
            }
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            picBird.Top += gravity;
            picPipeBottom.Left -= pipeSpeed;
            picPipeTop.Left -= pipeSpeed;


            if (picPipeBottom.Left < -80)
            {
                ResetPipes(this.ClientSize.Width + 50);
                score++;
                lblScore.Text = $"Счёт: {score}";
            }

            if(picBird.Bounds.IntersectsWith(picPipeBottom.Bounds) ||
            picBird.Bounds.IntersectsWith(picPipeTop.Bounds) ||
            picBird.Bounds.IntersectsWith(picGround.Bounds) ||
            picBird.Top < 0)
            {
                GameOver();
            }
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && gameTimer.Enabled)
                gravity = -10;
            else if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        private void GameForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
                gravity = 8;
        }

        public GameForm() : this(7, 0)
        {

        }

    }
}
