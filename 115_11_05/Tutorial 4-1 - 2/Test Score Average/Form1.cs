using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test_Score_Average
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 初始化表單上的所有控制項。
            InitializeComponent();
        }

        /// <summary>
        /// 按下「計算平均」按鈕時，讀取三次測驗成績並計算平均分數與成績等級。
        /// </summary>
        private void calculateButton_Click(object sender, EventArgs e)
        {
            // 宣告三次測驗成績與平均分數的變數。
            double test1, test2, test3, average;
            string grade;

            try
            {
                // 將文字框中的內容轉換為 double 數值。
                test1 = double.Parse(test1TextBox.Text);
                test2 = double.Parse(test2TextBox.Text);
                test3 = double.Parse(test3TextBox.Text);

                // 計算三次測驗成績的平均分數。
                average = (test1 + test2 + test3) / 3.0;
                averageLabel.Text = average.ToString("F1");

                // 根據平均分數判斷成績等級。
                if (average >= 60)
                {
                    // 平均分數大於或等於 60 分時，再細分 A、B、C、D 等級。
                    if (average >= 80)
                    {
                        // 平均分數大於或等於 80 分時，再判斷是否達到 A 等級。
                        if (average >= 90)
                        {
                            // 平均分數大於或等於 90 分，成績為 A。
                            grade = "A";
                        }
                        else
                        {
                            // 平均分數介於 80 分（含）與 90 分（不含）之間，成績為 B。
                            grade = "B";
                        }
                    }
                    else
                    {
                        // 平均分數介於 60 分（含）與 80 分（不含）之間。
                        if (average >= 70)
                        {
                            // 平均分數介於 70 分（含）與 80 分（不含）之間，成績為 C。
                            grade = "C";
                        }
                        else
                        {
                            // 平均分數介於 60 分（含）與 70 分（不含）之間，成績為 D。
                            grade = "D";
                        }
                    }
                }
                else
                {
                    // 平均分數低於 60 分，成績為 F。
                    grade = "F";
                }

                // 顯示平均分數與對應的成績等級。
               
                MessageBox.Show("成績等級:" + grade);
                  
            }
            catch (Exception ex)
            {
                // 輸入內容不是有效數字時，顯示錯誤訊息。
                MessageBox.Show(ex.Message, "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            // 清除三個成績輸入框及平均分數顯示標籤的內容。
            test1TextBox.Text = "";
            test2TextBox.Text = "";
            test3TextBox.Text = "";
            averageLabel.Text = "";

            // 將輸入焦點移回第一個成績輸入框。
            test1TextBox.Focus();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }
    }
}
