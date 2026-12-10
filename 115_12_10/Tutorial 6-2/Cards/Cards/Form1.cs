using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cards
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void showCardButton_Click(object sender, EventArgs e)
        {
            if (cardListBox.SelectedIndex != -1)
            {
                ShowCard(cardListBox.SelectedItem.ToString());
            }
            else
            {
                MessageBox.Show("請選擇一張牌。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        } 

        private void ShowCard(string cardName)
        {
            HideAllCards();

            switch (cardName)
            {
                case "黑桃A":
                    ShowAceSpades();
                    break;
                case "紅心10":
                    ShowTenHearts();
                    break;
                case "梅花K":
                    ShowKingClubs();
                    break;
                default:
                    MessageBox.Show("未知的牌。", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private void HideAllCards()
        {
            aceSpadesPictureBox.Visible = false;
            tenHeartsPictureBox.Visible = false;
            kingClubsPictureBox.Visible = false;
        }

        private void ShowAceSpades()
        {
            aceSpadesPictureBox.Visible = true;
        }

        private void ShowTenHearts()
        {
            tenHeartsPictureBox.Visible = true;
        }

        private void ShowKingClubs()
        {
            kingClubsPictureBox.Visible = true;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
