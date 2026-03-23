namespace _5element_DZ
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
            txtName = new TextBox();
            cbFormal = new CheckBox();
            btnGreet = new Button();
            lstHistory = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(357, 151);
            label1.Name = "label1";
            label1.Size = new Size(93, 20);
            label1.TabIndex = 0;
            label1.Text = "Введіть ім'я:";
            // 
            // txtName
            // 
            txtName.Location = new Point(456, 151);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 1;
            // 
            // cbFormal
            // 
            cbFormal.AutoSize = true;
            cbFormal.Location = new Point(456, 184);
            cbFormal.Name = "cbFormal";
            cbFormal.Size = new Size(96, 24);
            cbFormal.TabIndex = 2;
            cbFormal.Text = "Офіційно";
            cbFormal.UseVisualStyleBackColor = true;
            // 
            // btnGreet
            // 
            btnGreet.Location = new Point(456, 307);
            btnGreet.Name = "btnGreet";
            btnGreet.Size = new Size(125, 47);
            btnGreet.TabIndex = 3;
            btnGreet.Text = "Привітати";
            btnGreet.UseVisualStyleBackColor = true;
            btnGreet.Click += btnGreet_Click;
            // 
            // lstHistory
            // 
            lstHistory.FormattingEnabled = true;
            lstHistory.Location = new Point(204, 282);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(150, 104);
            lstHistory.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstHistory);
            Controls.Add(btnGreet);
            Controls.Add(cbFormal);
            Controls.Add(txtName);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private CheckBox cbFormal;
        private Button btnGreet;
        private ListBox lstHistory;
    }
}
