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

namespace North_America
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 初始化表單上的所有元件。
            InitializeComponent();
        }

        // 取得使用者選取的檔案名稱。

        // 開啟指定檔案，並將檔案內容顯示在國家清單中。
        

        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            string filename; // 儲存使用者選取的檔案名稱。

            // 取得使用者選取的檔案名稱。
            GetFileName(out filename);

            // 開啟指定檔案，並將檔案內容顯示在國家清單中。
            getCountries(filename);
        }

        private void GetFileName(out string filename)
        {
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                filename = openFile.FileName;// 使用者選取檔案，將檔案名稱存入 filename 變數。
            }
            else
            {               
                filename = string.Empty;// 使用者取消選取檔案，將 filename 設為空字串。
            }
        }

        private void getCountries(string filename)
        {
            try
            { 
                string countryName; // 儲存從檔案讀取的國家名稱。
                StreamReader inputFile = File.OpenText(filename); // 開啟指定檔案。

                countriesListBox.Items.Clear(); // 清空國家清單。

                while (!inputFile.EndOfStream) // 逐行讀取檔案內容，直到檔案結尾。
                {
                    countryName = inputFile.ReadLine(); // 讀取一行國家名稱。
                    countriesListBox.Items.Add(countryName); // 將國家名稱加入國家清單。
                }

                inputFile.Close(); // 關閉檔案。


            }
            catch (Exception ex)
            {
                MessageBox.Show($"發生錯誤: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }

    }
}
