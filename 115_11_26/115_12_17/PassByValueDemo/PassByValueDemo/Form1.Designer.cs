namespace PassByValueDemo
{
    partial class Form1
    {
        private System.Windows.Forms.Label lblOriginalValue;
        private System.Windows.Forms.TextBox txtOriginalValue;
        private System.Windows.Forms.Label lblChangingValue;
        private System.Windows.Forms.Label lblEditingValue;
        private System.Windows.Forms.Label lblModifiedValueCaption;
        private System.Windows.Forms.Label lblModifiedValue;
        private System.Windows.Forms.Button btnStart;

        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.lblOriginalValue = new System.Windows.Forms.Label();
            this.txtOriginalValue = new System.Windows.Forms.TextBox();
            this.lblChangingValue = new System.Windows.Forms.Label();
            this.lblEditingValue = new System.Windows.Forms.Label();
            this.lblModifiedValueCaption = new System.Windows.Forms.Label();
            this.lblModifiedValue = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblOriginalValue
            // 
            this.lblOriginalValue.AutoSize = true;
            this.lblOriginalValue.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblOriginalValue.Location = new System.Drawing.Point(45, 70);
            this.lblOriginalValue.Name = "lblOriginalValue";
            this.lblOriginalValue.Size = new System.Drawing.Size(200, 45);
            this.lblOriginalValue.TabIndex = 0;
            this.lblOriginalValue.Text = "原本的值：";
            // 
            // txtOriginalValue
            // 
            this.txtOriginalValue.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtOriginalValue.Location = new System.Drawing.Point(350, 67);
            this.txtOriginalValue.Name = "txtOriginalValue";
            this.txtOriginalValue.Size = new System.Drawing.Size(220, 55);
            this.txtOriginalValue.TabIndex = 1;
            // 
            // lblChangingValue
            // 
            this.lblChangingValue.AutoSize = true;
            this.lblChangingValue.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblChangingValue.Location = new System.Drawing.Point(45, 145);
            this.lblChangingValue.Name = "lblChangingValue";
            this.lblChangingValue.Size = new System.Drawing.Size(236, 45);
            this.lblChangingValue.TabIndex = 2;
            this.lblChangingValue.Text = "修改中的值：";
            // 
            // lblEditingValue
            // 
            this.lblEditingValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEditingValue.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblEditingValue.Location = new System.Drawing.Point(350, 142);
            this.lblEditingValue.Name = "lblEditingValue";
            this.lblEditingValue.Size = new System.Drawing.Size(220, 55);
            this.lblEditingValue.TabIndex = 3;
            this.lblEditingValue.Text = "-";
            this.lblEditingValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblModifiedValueCaption
            // 
            this.lblModifiedValueCaption.AutoSize = true;
            this.lblModifiedValueCaption.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblModifiedValueCaption.Location = new System.Drawing.Point(45, 220);
            this.lblModifiedValueCaption.Name = "lblModifiedValueCaption";
            this.lblModifiedValueCaption.Size = new System.Drawing.Size(272, 45);
            this.lblModifiedValueCaption.TabIndex = 4;
            this.lblModifiedValueCaption.Text = "修改過後的值：";
            // 
            // lblModifiedValue
            // 
            this.lblModifiedValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblModifiedValue.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblModifiedValue.Location = new System.Drawing.Point(350, 210);
            this.lblModifiedValue.Name = "lblModifiedValue";
            this.lblModifiedValue.Size = new System.Drawing.Size(220, 55);
            this.lblModifiedValue.TabIndex = 5;
            this.lblModifiedValue.Text = "-";
            this.lblModifiedValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnStart
            // 
            this.btnStart.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnStart.Location = new System.Drawing.Point(175, 315);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(180, 60);
            this.btnStart.TabIndex = 6;
            this.btnStart.Text = "開始";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(21F, 45F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(666, 430);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblModifiedValue);
            this.Controls.Add(this.lblModifiedValueCaption);
            this.Controls.Add(this.lblEditingValue);
            this.Controls.Add(this.lblChangingValue);
            this.Controls.Add(this.txtOriginalValue);
            this.Controls.Add(this.lblOriginalValue);
            this.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "傳值示範";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}

