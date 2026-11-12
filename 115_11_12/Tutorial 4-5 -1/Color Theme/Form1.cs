using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Color_Theme
{
    public partial class Form1 : Form
    {
        const int YELLOW = 1;
        const int RED = 2;
        const int WHITE = 3;
        const int NORMAL = 4;

        private int colorChoice = NORMAL;

        public Form1()
        {
            InitializeComponent();
        }

        private void yellowRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            colorChoice = YELLOW;
            BackColor = Color.Yellow;
        }

        private void redRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            colorChoice = RED;
            BackColor = Color.Red;
        }

        private void whiteRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            colorChoice = WHITE;
            BackColor = Color.White;
        }

        private void normalRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            colorChoice = NORMAL;
            BackColor = SystemColors.Control;
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            switch (colorChoice)
            {
                case YELLOW:
                    BackColor = Color.Yellow;
                    break;
                case RED:
                    BackColor = Color.Red;
                    break;
                case WHITE:
                    BackColor = Color.White;
                    break;
                case NORMAL:
                    BackColor = SystemColors.Control;
                    break;
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
