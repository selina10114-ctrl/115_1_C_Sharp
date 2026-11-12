using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ending_Balance
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 初始化表單元件。
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal balance; // 儲存起始餘額。
            int months; // 儲存月份數量。

            int counter = 1; // 計數器，用於追蹤月份。

            if (decimal.TryParse(startingBalTextBox.Text, out balance))
            { 
                if (int.TryParse(monthsTextBox.Text, out months))
                {
                    int count = 1; // 計數器，用於追蹤月份。
                    while (count <= months)
                    {
                        balance = balance * (1+ 0.005m); // 計算每個月的利息，假設利率為 0.5%。
                        detailListBox.Items.Add($"第 {count} 個月的本利和：{balance:C2}");
                        count = count + 1; // 增加計數器。 
                    }
                }
                else
                {
                    MessageBox.Show("請輸入有效的月份數量。");
                }
            }
            else
            {
                MessageBox.Show("請輸入有效的起始餘額。");
            }
            endingBalanceLabel.Text = balance.ToString("C2"); // 顯示最終的結餘。
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            // 清除輸入欄位、結餘顯示標籤及明細清單。
            startingBalTextBox.Text = "";
            monthsTextBox.Text = "";
            endingBalanceLabel.Text = "";
            detailListBox.Items.Clear();

            // 將輸入焦點移回起始餘額欄位。
            startingBalTextBox.Focus();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }
    }
}
