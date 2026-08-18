using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace Forms_Novo
{
    public partial class SplashScreen : Form
    {
        private Timer timer;
        private SoundPlayer player;
        public SplashScreen()
        {
            InitializeComponent();
        }

        //private void formSplashScreen_Load(object sender, EventArgs e)
        //{
            
        //}

        private void Timer_Tick(object sender, EventArgs e)
        {
            this.Opacity -= 0.01;
            if(this.Opacity <= 0)
            {
                timer.Stop();
                player.Stop();
                this.Hide();
                form_Menu Menu = new form_Menu();
                Menu.ShowDialog();
            }
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {
            this.Opacity = 1;
            player = new SoundPlayer(@"C:\Users\epsm\source\repos\Forms_Novo\Forms_Novo\memphis-trap-memphis-trap-wav-349366.wav");
            player.Play();

            timer = new Timer();
            timer.Interval = 100;
            timer.Tick += Timer_Tick;
            timer.Start();

        }
    }
}
