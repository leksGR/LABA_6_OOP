namespace Laba_6_OOP
{
    partial class FirstForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnContinue;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblAuthors;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnContinue = new Button();
            lblWelcome = new Label();
            lblAuthors = new Label();
            SuspendLayout();
            // 
            // btnContinue
            // 
            btnContinue.Location = new Point(378, 292);
            btnContinue.Margin = new Padding(3, 4, 3, 4);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(171, 53);
            btnContinue.TabIndex = 0;
            btnContinue.Text = "Продолжить";
            btnContinue.UseVisualStyleBackColor = true;
            btnContinue.Click += btnContinue_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.Location = new Point(226, 32);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(491, 74);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Лабораторная работа 6. \nМногопоточность и асинхронность";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAuthors
            // 
            lblAuthors.Font = new Font("Segoe UI", 18F);
            lblAuthors.Location = new Point(176, 169);
            lblAuthors.Name = "lblAuthors";
            lblAuthors.Size = new Size(594, 101);
            lblAuthors.TabIndex = 2;
            lblAuthors.Text = "Медведев А., Коноплева Н. \nВариант 14";
            lblAuthors.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FirstForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 402);
            Controls.Add(lblAuthors);
            Controls.Add(lblWelcome);
            Controls.Add(btnContinue);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FirstForm";
            Text = "Лабораторная работа №6";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}