using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Headbutton_Click(object sender, EventArgs e)
        {
            coinFlipHeads.Visible = true;
            coinFlipTails.Visible = false;

        }

        private void Tailsbutton_Click(object sender, EventArgs e)
        {
            coinFlipHeads.Visible = false;
            coinFlipTails.Visible = true;
        }

        private void coinFlipTails_Click(object sender, EventArgs e)
        {

        }
    }
}
