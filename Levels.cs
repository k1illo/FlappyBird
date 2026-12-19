using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlappyBird;

namespace SelectLevels
{
    public partial class SelectLevel : Form
    {

        public int SelectedSpeed { get; private set; } = 5;
        public int BestScore { get; set; }

        public SelectLevel(int currentBestScore = 0)
        {
            InitializeComponent();
            MusicManager.PlayMenuMusic();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            BestScore = currentBestScore;

            pnlEasy.Cursor = Cursors.Hand;
            pnlMedium.Cursor = Cursors.Hand;
            pnlHard.Cursor = Cursors.Hand;
            pnlBack.Cursor = Cursors.Hand;
        }

        // При нажатии на ЛЁГКИЙ сразу запускаем EasyGameForm
        private void pnlEasy_Click(object sender, EventArgs e)
        {
            // Передаём BestScore (или 0) и true — запуск из выбора уровней!
            picBackground gameForm = new picBackground(BestScore, true);
            this.Hide();
            gameForm.ShowDialog();

            BestScore = gameForm.SessionBestScore;
            bool backToMenu = gameForm.GoToMainMenu;
            gameForm.Dispose();

            if (backToMenu)
            {
                // Нажали MAIN MENU -> закрываем и SelectLevel, чтобы вернуться в MenuForm!
                this.Close();
            }
            else
            {
                // Нажали EXIT -> остаёмся на экране выбора уровней
                this.Show();
            }
        }

        // Кнопка НАЗАД (возвращает в MenuForm)
        private void pnlBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Средний уровень
        private void pnlMedium_Click(object sender, EventArgs e)
        {
            using (MediumGameForm gameForm = new MediumGameForm(BestScore))
            {
                this.Hide();
                gameForm.ShowDialog();
                BestScore = gameForm.SessionBestScore;

                if (gameForm.GoToMainMenu)
                    this.Close();
                else
                    this.Show();
            }
        }

        // Тяжёлый уровень
        private void pnlHard_Click(object sender, EventArgs e)
        {
            using (HardGameForm gameForm = new HardGameForm(BestScore))
            {
                this.Hide();
                gameForm.ShowDialog();
                BestScore = gameForm.SessionBestScore;

                if (gameForm.GoToMainMenu)
                    this.Close();
                else
                    this.Show();
            }
        }
    }
}
