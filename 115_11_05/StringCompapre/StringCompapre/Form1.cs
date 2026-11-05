namespace StringCompapre;
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

        private void compareButton_Click(object sender, EventArgs e)
    {
            string string1, string2;

            string1 = string1TextBox.Text;
            string2 = string2TextBox.Text;

            if (String.Compare(string1, string2) == 0)
            {
                MessageBox.Show("兩個字串相同");
            }
            else if (String.Compare(string1, string2) < 0)
            {
                MessageBox.Show($"{string1} 小於 {string2}");
            }
            else
            {
                MessageBox.Show($"{string1} 大於 {string2}");
            }
    }

        private void exitButton_Click(object sender, EventArgs e)
    {
        this.Close();
    }

}
