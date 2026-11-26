using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Speed_Converter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 初始化表單上的所有控制項。
            InitializeComponent();
        }

        private void displayButton_Click(object sender, EventArgs e)
        {
            // 設定速度轉換的起始值、結束值與間隔。
            const int START_SPEED = 60;
            const int END_SPEED = 130;
            const int INTERVAL = 10;
            // 設定公里換算為英里的換算係數。
            const double CONVERSION_FACTOR = 0.6214;

            // 待完成：依設定的範圍計算並顯示速度結果。
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }
    }
} 