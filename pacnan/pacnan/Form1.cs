using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pacnan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        bool goup, godown, goleft, goright = false;
        PictureBox[] pictureBoxes;


        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Interval = 5;
            timer1.Enabled =true;
            pictureBoxes = new PictureBox[3]
            {
                pictureBox6,
                pictureBox7,
                pictureBox8
            };
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (goup == true)
            {
                pacman.Top -= 5;

            }
            if (godown == true)
            {
                pacman.Top += 5;

            }
            if (goleft == true)
            {
                pacman.Left -= 5;

            }
            if (goright == true)
            {
                pacman.Left += 5;
            }



            for (int i = 0; i < 3; i++)
            {
                if (pacman.Bounds.IntersectsWith(pictureBoxes[i].Bounds))

                {
                    pictureBoxes[i].Visible = false;
                }
            }

                
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Up)
            //{
            //    goup = false;
            //}
            //if (e.KeyCode == Keys.Down)
            //{
            //    godown = false;
            //}
            //if (e.KeyCode == Keys.Left)
            //{
            //    goleft = false;
            //}
            //if (e.KeyCode == Keys.Right)
            //{
            //    goright = false;
            //}
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            goup = godown = goleft = goright = false;
            if (e.KeyCode == Keys.Up)
            {
                goup = true;
                pacman.Image = Properties.Resources.pacmanup;

            }
            if (e.KeyCode == Keys.Down)
            {
                godown = true;
                pacman.Image = Properties.Resources.pacmandown;
            }
            if (e.KeyCode == Keys.Left)
            {
                goleft = true;
                pacman.Image = Properties.Resources.pacmanleft;
            }
            if (e.KeyCode == Keys.Right)
            {
                goright = true;
                pacman.Image = Properties.Resources.pacman;
            }
        }
    
    }
}
