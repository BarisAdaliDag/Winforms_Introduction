namespace _05Elements3_ComboBox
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
            groupBox1 = new GroupBox();
            number2MaskedTextBox = new MaskedTextBox();
            number1MaskedTextBox = new MaskedTextBox();
            groupBox2 = new GroupBox();
            operatorComboBox = new ComboBox();
            processButton = new Button();
            groupBox3 = new GroupBox();
            resultsListBox = new ListBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(number2MaskedTextBox);
            groupBox1.Controls.Add(number1MaskedTextBox);
            groupBox1.Location = new Point(15, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(450, 106);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sayılar";
            // 
            // number2MaskedTextBox
            // 
            number2MaskedTextBox.Location = new Point(8, 64);
            number2MaskedTextBox.Mask = "00000000";
            number2MaskedTextBox.Name = "number2MaskedTextBox";
            number2MaskedTextBox.Size = new Size(434, 27);
            number2MaskedTextBox.TabIndex = 1;
            // 
            // number1MaskedTextBox
            // 
            number1MaskedTextBox.Location = new Point(8, 28);
            number1MaskedTextBox.Mask = "00000000";
            number1MaskedTextBox.Name = "number1MaskedTextBox";
            number1MaskedTextBox.Size = new Size(434, 27);
            number1MaskedTextBox.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(operatorComboBox);
            groupBox2.Location = new Point(15, 126);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(450, 72);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Operatör";
            // 
            // operatorComboBox
            // 
            operatorComboBox.FormattingEnabled = true;
            operatorComboBox.Items.AddRange(new object[] { "+", "-", "/", "*" });
            operatorComboBox.Location = new Point(8, 28);
            operatorComboBox.Name = "operatorComboBox";
            operatorComboBox.Size = new Size(434, 28);
            operatorComboBox.TabIndex = 0;
            // 
            // processButton
            // 
            processButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            processButton.Location = new Point(15, 208);
            processButton.Name = "processButton";
            processButton.Size = new Size(450, 42);
            processButton.TabIndex = 2;
            processButton.Text = "İşlemi Yap";
            processButton.UseVisualStyleBackColor = true;
            processButton.Click += processButton_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(resultsListBox);
            groupBox3.Location = new Point(15, 258);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(450, 178);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Sonuçlar";
            // 
            // resultsListBox
            // 
            resultsListBox.FormattingEnabled = true;
            resultsListBox.ItemHeight = 20;
            resultsListBox.Location = new Point(8, 28);
            resultsListBox.Name = "resultsListBox";
            resultsListBox.Size = new Size(434, 124);
            resultsListBox.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuBar;
            ClientSize = new Size(480, 450);
            Controls.Add(groupBox3);
            Controls.Add(processButton);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private MaskedTextBox number2MaskedTextBox;
        private MaskedTextBox number1MaskedTextBox;
        private GroupBox groupBox2;
        private ComboBox operatorComboBox;
        private Button processButton;
        private GroupBox groupBox3;
        private ListBox resultsListBox;
    }
}
