namespace _02Elements
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            label1 = new Label();
            mailTextBox = new TextBox();
            girisYapButton = new Button();
            panel1 = new Panel();
            sonucLabel = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Historic", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(31, 30);
            label1.Name = "label1";
            label1.Size = new Size(142, 31);
            label1.TabIndex = 0;
            label1.Text = "Giris Formu";
            label1.Click += label1_Click;
            // 
            // mailTextBox
            // 
            mailTextBox.Location = new Point(31, 81);
            mailTextBox.Name = "mailTextBox";
            mailTextBox.Size = new Size(408, 27);
            mailTextBox.TabIndex = 1;
            // 
            // girisYapButton
            // 
            girisYapButton.Font = new Font("Segoe UI Symbol", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            girisYapButton.Location = new Point(30, 132);
            girisYapButton.Name = "girisYapButton";
            girisYapButton.Size = new Size(409, 48);
            girisYapButton.TabIndex = 2;
            girisYapButton.Text = "Giriş yap";
            girisYapButton.UseVisualStyleBackColor = true;
            girisYapButton.Click += girisYapButton_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Info;
            panel1.Controls.Add(sonucLabel);
            panel1.Location = new Point(35, 199);
            panel1.Name = "panel1";
            panel1.Size = new Size(404, 125);
            panel1.TabIndex = 3;
            // 
            // sonucLabel
            // 
            sonucLabel.AutoSize = true;
            sonucLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            sonucLabel.Location = new Point(158, 40);
            sonucLabel.Name = "sonucLabel";
            sonucLabel.Size = new Size(0, 38);
            sonucLabel.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 363);
            Controls.Add(panel1);
            Controls.Add(girisYapButton);
            Controls.Add(mailTextBox);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox mailTextBox;
        private Button girisYapButton;
        private Panel panel1;
        private Label sonucLabel;
    }
}
