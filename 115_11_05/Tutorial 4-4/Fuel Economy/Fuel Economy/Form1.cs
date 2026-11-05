using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fuel_Economy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            double km;// 儲存行駛公里數。
            double liter;// 儲存使用汽油公升數。
            double kmpl; // 儲存每公升汽油行駛公里數。

            if (double.TryParse(kmTextBox.Text, out km))
            {
                if (double.TryParse(literTextBox.Text, out liter))
                {
                    if (km > 0 && liter > 0)
                    {
                        kmpl = km / liter;
                        kmplLabel.Text = kmpl.ToString("F2") + " 公里/公升";
                    }
                    else
                    {
                        MessageBox.Show("請輸入大於零的數");
                    }
                }
                else
                {
                    MessageBox.Show("請輸入大於零的數");
                }
            }
            else
            {
                MessageBox.Show("請輸入大於零的數");
            }


        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }
    }
}
