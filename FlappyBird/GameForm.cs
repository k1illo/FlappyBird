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

        int pipeSpeed = 6;
        int gravity = 8;
        int score = 0;
        int bestScore = 0;
        Random rnd = new Random();
        public GameForm()
        {
            InitializeComponent();
        }
    }
}
