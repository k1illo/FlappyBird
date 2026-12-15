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
            int speed = cmbDifficulty.SelectedIndex switch
            {
                0 => 5, //Легкий
                2 => 9, //Сложный
                _ => 7  //Средний
            };

            GameForm gameForm = new GameForm(speed, this);

            this.Hide();
            gameForm.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
