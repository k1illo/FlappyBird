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
    public partial class HardGameForm : Form
    {
        public HardGameForm()
        {
            InitializeComponent();
            MusicManager.StopMusic(); // <-- Вписать сюда (музыка выключится, когда начнётся уровень)

            // <-- Вписать эту строчку тоже сюда (музыка сама включится обратно, как только окно уровня закроется)
            this.FormClosed += (s, e) => MusicManager.PlayMenuMusic();
        }
    }
}
