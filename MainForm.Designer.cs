namespace Laba_6_OOP
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTime = new Label();
            lblLength = new Label();
            numLength = new NumericUpDown();
            lblMin = new Label();
            numMin = new NumericUpDown();
            lblMax = new Label();
            numMax = new NumericUpDown();
            btnCreate = new Button();
            btnFindMax = new Button();
            btnCalcSum = new Button();
            lblMaxResult = new Label();
            lblSumResult = new Label();
            lblEvent = new Label();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)numLength).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMax).BeginInit();
            SuspendLayout();
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 10F);
            lblTime.Location = new Point(54, 43);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(69, 23);
            lblTime.TabIndex = 13;
            lblTime.Text = "Время: ";
            // 
            // lblLength
            // 
            lblLength.AutoSize = true;
            lblLength.Location = new Point(54, 94);
            lblLength.Name = "lblLength";
            lblLength.Size = new Size(56, 20);
            lblLength.TabIndex = 12;
            lblLength.Text = "Длина:";
            // 
            // numLength
            // 
            numLength.Location = new Point(189, 90);
            numLength.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numLength.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numLength.Name = "numLength";
            numLength.Size = new Size(120, 27);
            numLength.TabIndex = 11;
            numLength.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Location = new Point(54, 129);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(116, 20);
            lblMin.TabIndex = 10;
            lblMin.Text = "Мин. значение:";
            // 
            // numMin
            // 
            numMin.Location = new Point(189, 125);
            numMin.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numMin.Minimum = new decimal(new int[] { -1000000, 0, 0, int.MinValue });
            numMin.Name = "numMin";
            numMin.Size = new Size(120, 27);
            numMin.TabIndex = 9;
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Location = new Point(54, 164);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(120, 20);
            lblMax.TabIndex = 8;
            lblMax.Text = "Макс. значение:";
            // 
            // numMax
            // 
            numMax.Location = new Point(189, 160);
            numMax.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numMax.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMax.Name = "numMax";
            numMax.Size = new Size(120, 27);
            numMax.TabIndex = 7;
            numMax.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(54, 209);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(150, 29);
            btnCreate.TabIndex = 6;
            btnCreate.Text = "Создать вектор";
            btnCreate.Click += CreateButton_Click;
            // 
            // btnFindMax
            // 
            btnFindMax.Location = new Point(578, 94);
            btnFindMax.Name = "btnFindMax";
            btnFindMax.Size = new Size(150, 29);
            btnFindMax.TabIndex = 5;
            btnFindMax.Text = "Найти максимум";
            btnFindMax.Click += FoundButton_Click;
            // 
            // btnCalcSum
            // 
            btnCalcSum.Location = new Point(578, 144);
            btnCalcSum.Name = "btnCalcSum";
            btnCalcSum.Size = new Size(150, 29);
            btnCalcSum.TabIndex = 4;
            btnCalcSum.Text = "Вычислить сумму";
            btnCalcSum.Click += SumButton_Click;
            // 
            // lblMaxResult
            // 
            lblMaxResult.AutoSize = true;
            lblMaxResult.Location = new Point(401, 97);
            lblMaxResult.Name = "lblMaxResult";
            lblMaxResult.Size = new Size(171, 20);
            lblMaxResult.TabIndex = 3;
            lblMaxResult.Text = "Максимум: (не найден)";
            // 
            // lblSumResult
            // 
            lblSumResult.AutoSize = true;
            lblSumResult.Location = new Point(401, 148);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.Size = new Size(152, 20);
            lblSumResult.TabIndex = 2;
            lblSumResult.Text = "Сумма: (не найдена)";
            // 
            // lblEvent
            // 
            lblEvent.AutoSize = true;
            lblEvent.Location = new Point(54, 279);
            lblEvent.Name = "lblEvent";
            lblEvent.Size = new Size(173, 20);
            lblEvent.TabIndex = 1;
            lblEvent.Text = "Последнее событие: ---";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(578, 368);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(150, 29);
            btnExit.TabIndex = 0;
            btnExit.Text = "Выход";
            btnExit.Click += ExitButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(758, 414);
            Controls.Add(btnExit);
            Controls.Add(lblEvent);
            Controls.Add(lblSumResult);
            Controls.Add(lblMaxResult);
            Controls.Add(btnCalcSum);
            Controls.Add(btnFindMax);
            Controls.Add(btnCreate);
            Controls.Add(numMax);
            Controls.Add(lblMax);
            Controls.Add(numMin);
            Controls.Add(lblMin);
            Controls.Add(numLength);
            Controls.Add(lblLength);
            Controls.Add(lblTime);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            Text = "Главная форма";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)numLength).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMax).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblTime;
        private Label lblLength;
        private NumericUpDown numLength;
        private Label lblMin;
        private NumericUpDown numMin;
        private Label lblMax;
        private NumericUpDown numMax;
        private Button btnCreate;
        private Button btnFindMax;
        private Button btnCalcSum;
        private Label lblMaxResult;
        private Label lblSumResult;
        private Label lblEvent;
        private Button btnExit;
    }
}