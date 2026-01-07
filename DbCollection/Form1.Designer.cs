namespace DbCollection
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
            Label label1;
            Label age;
            Label label3;
            nameField = new TextBox();
            button1 = new Button();
            ageText = new TextBox();
            comboBox = new ComboBox();
            label1 = new Label();
            age = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(146, 49);
            label1.Name = "label1";
            label1.Size = new Size(97, 41);
            label1.TabIndex = 0;
            label1.Text = "Name";
            label1.UseMnemonic = false;
            // 
            // age
            // 
            age.AutoSize = true;
            age.Font = new Font("Segoe UI", 15F);
            age.Location = new Point(132, 169);
            age.Name = "age";
            age.Size = new Size(71, 41);
            age.TabIndex = 3;
            age.Text = "Age";
            age.UseMnemonic = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F);
            label3.Location = new Point(509, 71);
            label3.Name = "label3";
            label3.Size = new Size(116, 41);
            label3.TabIndex = 5;
            label3.Text = "Gender";
            label3.UseMnemonic = false;
            // 
            // nameField
            // 
            nameField.Font = new Font("Segoe UI", 15F);
            nameField.Location = new Point(75, 114);
            nameField.Name = "nameField";
            nameField.Size = new Size(237, 47);
            nameField.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(467, 262);
            button1.Name = "button1";
            button1.Size = new Size(139, 36);
            button1.TabIndex = 2;
            button1.Text = "Ok";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // ageText
            // 
            ageText.Font = new Font("Segoe UI", 15F);
            ageText.Location = new Point(61, 234);
            ageText.Name = "ageText";
            ageText.Size = new Size(237, 47);
            ageText.TabIndex = 4;
            // 
            // comboBox
            // 
            comboBox.FormattingEnabled = true;
            comboBox.Items.AddRange(new object[] { "Male", "Female" });
            comboBox.Location = new Point(482, 128);
            comboBox.Name = "comboBox";
            comboBox.Size = new Size(182, 33);
            comboBox.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(comboBox);
            Controls.Add(label3);
            Controls.Add(ageText);
            Controls.Add(age);
            Controls.Add(button1);
            Controls.Add(nameField);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox nameField;
        private Button button1;
        private TextBox ageText;
        private ComboBox comboBox;
    }
}
