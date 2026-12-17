using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pay_and_Bonus
{
    public partial class Form1 : Form
    {
        // 設定退休金提撥比例為 5%。
        private const decimal CONTRIB_RATE = 0.05m;

        public Form1()
        {
            // 初始化表單上的所有元件。
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            // 宣告用來存放總毛薪資與獎金的變數。
            decimal grossPay = 0m;
            decimal bonus = 0m;

            // 驗證輸入資料後，計算並顯示退休金提撥金額。
            if (InputIsValid(ref grossPay, ref bonus))
            {
                decimal contribution = CalculateContribution(grossPay, bonus);

                // 將計算結果以貨幣格式顯示。
                contributionLabel.Text = contribution.ToString("C");
            }
        }

        private bool InputIsValid(ref decimal grossPay, ref decimal bonus)
        {
            // 先假設輸入資料有效。
            bool isValid = true;

            // 先驗證總毛薪資，再驗證獎金金額。
            if (!decimal.TryParse(grossPayTextBox.Text, out grossPay))
            {
                isValid = false;
                MessageBox.Show("總薪資格式錯誤");
            }
            else
            {
                if (decimal.TryParse(bonusTextBox.Text, out bonus))
                {
                    isValid = true;
                }
                else
                {
                    isValid = false;
                    MessageBox.Show("獎金格式錯誤");
                }
            }

            // 回傳輸入資料是否全部有效。
            return isValid;
        }

        // 計算總毛薪資與獎金的退休金提撥金額。
        private decimal CalculateContribution(decimal grossPay, decimal bonus)
        {
            return (grossPay + bonus) * CONTRIB_RATE;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }
    }
}
