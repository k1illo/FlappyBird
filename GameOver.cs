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
    public partial class GameOver : Form
    {
        public GameOver()
        {
            InitializeComponent();
            MusicManager.PlayMenuMusic();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(1000, 600);
            this.BackgroundImageLayout = ImageLayout.Stretch;


            SetupButtonPanel(pnlRestart);
            SetupButtonPanel(pnlMenu);
            SetupButtonPanel(pnlExit);
        }
        private void SetupButtonPanel(Panel pnl)
        {
            pnl.BackColor = Color.Transparent;
            pnl.BorderStyle = BorderStyle.None;
            pnl.Cursor = Cursors.Hand;
        }

        private void pnlRestart_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private void pnlMenu_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void pnlExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Abort;
            this.Close();
        }
    }
}
