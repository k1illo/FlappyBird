using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlappyBird;
using MenuForm.Properties;
using SelectLevels;

namespace MenuForm
{
    public partial class MenuForm : Form
    {
        public int BestScore { get; set; } = 0;

        private int selectedSpeed = 5;
        public MenuForm()
        {
            InitializeComponent();
            MusicManager.PlayMenuMusic();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void pnlExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pnlPlay_Click(object sender, EventArgs e)
        {
            picBackground gameForm = new picBackground(BestScore, false);
            this.Hide();
            gameForm.ShowDialog();

            BestScore = gameForm.SessionBestScore;
            bool openLevels = gameForm.GoToLevels;
            gameForm.Dispose();

            if (openLevels)
            {
                // Нажали EXIT в бонусном уровне -> переходим к выбору уровней
                pnlLevels_Click(sender, e);
            }
            else
            {
                // Нажали MAIN MENU -> возвращаемся в главное меню
                this.Show();
            }
        }


        private void pnlLevels_Click(object sender, EventArgs e)
        {
            SelectLevel levelsForm = new SelectLevel(BestScore);
            this.Hide();
            levelsForm.ShowDialog();

            BestScore = levelsForm.BestScore;
            levelsForm.Dispose();
            this.Show();
        }

        private void pnlSettings_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (Settings.Settings settingsForm = new Settings.Settings())
            {
                settingsForm.ShowDialog();
            }
            this.Show();
        }
    }
}
