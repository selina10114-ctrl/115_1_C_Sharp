namespace StringCompapre;
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Label lblString1;
        private Label lblString2;
        private TextBox string1TextBox;
        private TextBox string2TextBox;
        private Button compareButton;
        private Button exitButton;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblString1 = new Label();
        lblString2 = new Label();
        string1TextBox = new TextBox();
        string2TextBox = new TextBox();
        compareButton = new Button();
        exitButton = new Button();
        SuspendLayout();
        // 
        // lblString1
        // 
        lblString1.AutoSize = true;
        lblString1.Location = new Point(71, 51);
        lblString1.Margin = new Padding(5, 0, 5, 0);
        lblString1.Name = "lblString1";
        lblString1.Size = new Size(56, 23);
        lblString1.TabIndex = 0;
        lblString1.Text = "字串1";
        // 
        // lblString2
        // 
        lblString2.AutoSize = true;
        lblString2.Location = new Point(71, 103);
        lblString2.Margin = new Padding(5, 0, 5, 0);
        lblString2.Name = "lblString2";
        lblString2.Size = new Size(56, 23);
        lblString2.TabIndex = 1;
        lblString2.Text = "字串2";
        // 
        // string1TextBox
        // 
        string1TextBox.Location = new Point(173, 46);
        string1TextBox.Margin = new Padding(5, 4, 5, 4);
        string1TextBox.Name = "string1TextBox";
        string1TextBox.Size = new Size(343, 30);
        string1TextBox.TabIndex = 2;
        // 
        // string2TextBox
        // 
        string2TextBox.Location = new Point(173, 98);
        string2TextBox.Margin = new Padding(5, 4, 5, 4);
        string2TextBox.Name = "string2TextBox";
        string2TextBox.Size = new Size(343, 30);
        string2TextBox.TabIndex = 3;
        // 
        // compareButton
        // 
        compareButton.Location = new Point(173, 160);
        compareButton.Margin = new Padding(5, 4, 5, 4);
        compareButton.Name = "compareButton";
        compareButton.Size = new Size(141, 39);
        compareButton.TabIndex = 4;
        compareButton.Text = "比較";
        compareButton.UseVisualStyleBackColor = true;
        compareButton.Click += compareButton_Click;
        // 
        // exitButton
        // 
        exitButton.Location = new Point(377, 160);
        exitButton.Margin = new Padding(5, 4, 5, 4);
        exitButton.Name = "exitButton";
        exitButton.Size = new Size(141, 39);
        exitButton.TabIndex = 5;
        exitButton.Text = "離開";
        exitButton.UseVisualStyleBackColor = true;
        exitButton.Click += exitButton_Click;
        // 
        // Form1
        // 
        AcceptButton = compareButton;
        AutoScaleDimensions = new SizeF(11F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(597, 248);
        Controls.Add(exitButton);
        Controls.Add(compareButton);
        Controls.Add(string2TextBox);
        Controls.Add(string1TextBox);
        Controls.Add(lblString2);
        Controls.Add(lblString1);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Margin = new Padding(5, 4, 5, 4);
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "字串比較";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
