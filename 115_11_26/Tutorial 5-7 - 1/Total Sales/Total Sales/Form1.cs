using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Total_Sales
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            // 計算按鈕點擊事件處理
            try
            {
                StreamReader inputFile;
                decimal total = 0m; // 初始化總銷售額為0


                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    inputFile = File.OpenText(openFile.FileName);
                    

                    while (!inputFile.EndOfStream)
                    {

                        if (decimal.TryParse(inputFile.ReadLine(), out decimal sales))
                        {
                            total += sales; // 累加銷售額                       
                        }
                        else
                        {
                            MessageBox.Show("檔案包含無效的銷售額數據");
                            inputFile.Close();
                            return;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("未選擇檔案。");
                    return; // 如果使用者取消選擇檔案，則返回
                }

                
                inputFile.Close();
                totalLabel.Text = total.ToString("C"); // 顯示總銷售額，格式化為貨幣
            }
            catch (Exception ex)
            {
                MessageBox.Show($"發生錯誤：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單
            this.Close();
        }
    }
}
