using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlappyBird;

namespace MenuForm
{
    public partial class MenuForm : Form
    {

        public int BestScore { get; set; } = 0;

        public MenuForm()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox= false;
            this.StartPosition = FormStartPosition.CenterScreen;

            if (cmbDifficulty.Items.Count > 0)
            {
                cmbDifficulty.SelectedIndex = 1;
            }

            UpdateBestScoreLabel();
        }

        public void UpdateBestScoreLabel()
        {
            lblBestScore.Text = $"Лучший счет: {BestScore}";
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            int speed = 7;
            if (cmbDifficulty.SelectedIndex == 0) speed = 5;
            else if (cmbDifficulty.SelectedIndex == 2) speed = 9;



            using (GameForm gameForm = new GameForm(speed, BestScore))
            {
                this.Hide();
                gameForm.ShowDialog();

                BestScore = gameForm.SessionBestScore;
                UpdateBestScoreLabel();
                this.Show();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
