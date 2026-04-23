using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RGBcolor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            trackBar1.Maximum = 255;
            trackBar2.Maximum = 255;
            trackBar3.Maximum = 255;

            trackBar1.Scroll += UpdateColor;
            trackBar2.Scroll += UpdateColor;
            trackBar3.Scroll += UpdateColor;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void UpdateColor(object sender, EventArgs e)
        {
            int r = trackBar1.Value;
            int g = trackBar2.Value;
            int b = trackBar3.Value;

            label1.Text = "R: " + r;
            label2.Text = "G: " + g;
            label3.Text = "B: " + b;

            panel1.BackColor = Color.FromArgb(r, g, b);
        }
    }
}
