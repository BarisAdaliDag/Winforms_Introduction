namespace _04Elements2_RadioButton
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
            erkekRadioButton = new RadioButton();
            kadinRadioButton = new RadioButton();
            digerRadioButton = new RadioButton();
            teknolojiCheckBox = new CheckBox();
            muzikCheckBox = new CheckBox();
            sporCheckBox = new CheckBox();
            kaydetButton = new Button();
            SuspendLayout();
            // 
            // erkekRadioButton
            // 
            erkekRadioButton.AutoSize = true;
            erkekRadioButton.Location = new Point(20, 20);
            erkekRadioButton.Name = "erkekRadioButton";
            erkekRadioButton.Size = new Size(66, 24);
            erkekRadioButton.TabIndex = 0;
            erkekRadioButton.TabStop = true;
            erkekRadioButton.Text = "Erkek";
            erkekRadioButton.UseVisualStyleBackColor = true;
            // 
            // kadinRadioButton
            // 
            kadinRadioButton.AutoSize = true;
            kadinRadioButton.Location = new Point(20, 65);
            kadinRadioButton.Name = "kadinRadioButton";
            kadinRadioButton.Size = new Size(68, 24);
            kadinRadioButton.TabIndex = 1;
            kadinRadioButton.TabStop = true;
            kadinRadioButton.Text = "Kadın";
            kadinRadioButton.UseVisualStyleBackColor = true;
            // 
            // digerRadioButton
            // 
            digerRadioButton.AutoSize = true;
            digerRadioButton.Location = new Point(20, 110);
            digerRadioButton.Name = "digerRadioButton";
            digerRadioButton.Size = new Size(68, 24);
            digerRadioButton.TabIndex = 2;
            digerRadioButton.TabStop = true;
            digerRadioButton.Text = "Diğer";
            digerRadioButton.UseVisualStyleBackColor = true;
            // 
            // teknolojiCheckBox
            // 
            teknolojiCheckBox.AutoSize = true;
            teknolojiCheckBox.Location = new Point(20, 170);
            teknolojiCheckBox.Name = "teknolojiCheckBox";
            teknolojiCheckBox.Size = new Size(95, 24);
            teknolojiCheckBox.TabIndex = 3;
            teknolojiCheckBox.Text = "Teknoloji";
            teknolojiCheckBox.UseVisualStyleBackColor = true;
            // 
            // muzikCheckBox
            // 
            muzikCheckBox.AutoSize = true;
            muzikCheckBox.Location = new Point(175, 170);
            muzikCheckBox.Name = "muzikCheckBox";
            muzikCheckBox.Size = new Size(70, 24);
            muzikCheckBox.TabIndex = 4;
            muzikCheckBox.Text = "Müzik";
            muzikCheckBox.UseVisualStyleBackColor = true;
            // 
            // sporCheckBox
            // 
            sporCheckBox.AutoSize = true;
            sporCheckBox.Location = new Point(320, 170);
            sporCheckBox.Name = "sporCheckBox";
            sporCheckBox.Size = new Size(62, 24);
            sporCheckBox.TabIndex = 5;
            sporCheckBox.Text = "Spor";
            sporCheckBox.UseVisualStyleBackColor = true;
            // 
            // kaydetButton
            // 
            kaydetButton.Location = new Point(20, 220);
            kaydetButton.Name = "kaydetButton";
            kaydetButton.Size = new Size(410, 55);
            kaydetButton.TabIndex = 6;
            kaydetButton.Text = "Kaydet";
            kaydetButton.UseVisualStyleBackColor = true;
            kaydetButton.Click += kaydetButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(450, 300);
            Controls.Add(kaydetButton);
            Controls.Add(sporCheckBox);
            Controls.Add(muzikCheckBox);
            Controls.Add(teknolojiCheckBox);
            Controls.Add(digerRadioButton);
            Controls.Add(kadinRadioButton);
            Controls.Add(erkekRadioButton);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton erkekRadioButton;
        private RadioButton kadinRadioButton;
        private RadioButton digerRadioButton;
        private CheckBox teknolojiCheckBox;
        private CheckBox muzikCheckBox;
        private CheckBox sporCheckBox;
        private Button kaydetButton;
    }
}
