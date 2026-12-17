using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cups_To_Ounces
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 按下「換算」按鈕時，讀取杯數並計算液體盎司。
        private void convertButton_Click(object sender, EventArgs e)
        {
            double cups;

            // 嘗試將使用者輸入的杯數轉換為 double 型別。
            if (double.TryParse(cupsTextBox.Text, out cups))
            {
                double ounces = Cups_To_Ounces(cups);

                // 將換算結果顯示至小數點後兩位。
                ouncesLabel.Text = ounces.ToString("F2");
            }
            else
            {
                // 輸入無效時顯示錯誤訊息。
                MessageBox.Show("請輸入有效的杯數。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 將杯數換算為液體盎司，1 杯等於 8 液體盎司。
        private double Cups_To_Ounces(double cups)
        {
            return cups * 8;// 1 杯 = 8 液體盎司
        }

        // 按下「離開」按鈕時關閉目前表單。
        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
