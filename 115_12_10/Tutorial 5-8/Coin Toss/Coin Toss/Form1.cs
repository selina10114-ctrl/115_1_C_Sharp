using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coin_Toss
{
    public partial class Form1 : Form
    {
        private readonly System.Random random = new System.Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void tossButton_Click(object sender, EventArgs e)
        {
            int sideUp1 = random.Next(2);
            int sideUp2 = random.Next(2);

            headsPictureBox.Visible = sideUp1 == 0;
            tailsPictureBox.Visible = sideUp1 != 0;

            pictureBox1.Visible = sideUp2 == 0;
            pictureBox2.Visible = sideUp2 != 0;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void headsPictureBox_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            headsPictureBox.Visible = false;
            pictureBox1.Visible = false;
            tailsPictureBox.Visible = false;
            pictureBox2.Visible = false;
        }
    }
}
