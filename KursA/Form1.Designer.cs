namespace KursA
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
            labelMatrixA = new Label();
            labelMatrixB = new Label();
            labelResult = new Label();
            labelType1 = new Label();
            labelType2 = new Label();
            labelRows1 = new Label();
            labelCols1 = new Label();
            labelRows2 = new Label();
            labelCols2 = new Label();
            labelScalar = new Label();
            comboBoxMatrixType1 = new ComboBox();
            comboBoxMatrixType2 = new ComboBox();
            numericRows1 = new NumericUpDown();
            numericCols1 = new NumericUpDown();
            numericRows2 = new NumericUpDown();
            numericCols2 = new NumericUpDown();
            numericScalar = new NumericUpDown();
            buttonGenerate1 = new Button();
            buttonGenerate2 = new Button();
            dataGridViewA = new DataGridView();
            dataGridViewB = new DataGridView();
            dataGridViewResult = new DataGridView();
            buttonAdd = new Button();
            buttonSubtract = new Button();
            buttonMultiply = new Button();
            buttonScalarMultiply = new Button();
            buttonTransposeA = new Button();
            buttonTransposeB = new Button();
            buttonDeterminantA = new Button();
            buttonDeterminantB = new Button();
            groupBoxSettingsA = new GroupBox();
            groupBoxSettingsB = new GroupBox();
            groupBoxOperations = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)numericRows1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericCols1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericRows2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericCols2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericScalar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).BeginInit();
            groupBoxSettingsA.SuspendLayout();
            groupBoxSettingsB.SuspendLayout();
            groupBoxOperations.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxSettingsA
            // 
            groupBoxSettingsA.Controls.Add(labelType1);
            groupBoxSettingsA.Controls.Add(comboBoxMatrixType1);
            groupBoxSettingsA.Controls.Add(labelRows1);
            groupBoxSettingsA.Controls.Add(numericRows1);
            groupBoxSettingsA.Controls.Add(labelCols1);
            groupBoxSettingsA.Controls.Add(numericCols1);
            groupBoxSettingsA.Controls.Add(buttonGenerate1);
            groupBoxSettingsA.Location = new Point(12, 9);
            groupBoxSettingsA.Name = "groupBoxSettingsA";
            groupBoxSettingsA.Size = new Size(360, 65);
            groupBoxSettingsA.TabIndex = 0;
            groupBoxSettingsA.TabStop = false;
            groupBoxSettingsA.Text = "Налаштування матриці A";
            // 
            // labelType1
            // 
            labelType1.AutoSize = true;
            labelType1.Location = new Point(6, 25);
            labelType1.Name = "labelType1";
            labelType1.Size = new Size(30, 15);
            labelType1.TabIndex = 0;
            labelType1.Text = "Тип:";
            // 
            // comboBoxMatrixType1
            // 
            comboBoxMatrixType1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxMatrixType1.FormattingEnabled = true;
            comboBoxMatrixType1.Items.AddRange(new object[] { "Квадратна", "Прямокутна", "Одинична", "Діагональна", "Рядок-вектор", "Стовпець-вектор" });
            comboBoxMatrixType1.Location = new Point(40, 22);
            comboBoxMatrixType1.Name = "comboBoxMatrixType1";
            comboBoxMatrixType1.Size = new Size(110, 23);
            comboBoxMatrixType1.TabIndex = 1;
            comboBoxMatrixType1.SelectedIndexChanged += comboBoxMatrixType1_SelectedIndexChanged;
            // 
            // labelRows1
            // 
            labelRows1.AutoSize = true;
            labelRows1.Location = new Point(156, 25);
            labelRows1.Name = "labelRows1";
            labelRows1.Size = new Size(18, 15);
            labelRows1.TabIndex = 2;
            labelRows1.Text = "R:";
            // 
            // numericRows1
            // 
            numericRows1.Location = new Point(175, 22);
            numericRows1.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericRows1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericRows1.Name = "numericRows1";
            numericRows1.Size = new Size(40, 23);
            numericRows1.TabIndex = 3;
            numericRows1.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // labelCols1
            // 
            labelCols1.AutoSize = true;
            labelCols1.Location = new Point(220, 25);
            labelCols1.Name = "labelCols1";
            labelCols1.Size = new Size(18, 15);
            labelCols1.TabIndex = 4;
            labelCols1.Text = "C:";
            // 
            // numericCols1
            // 
            numericCols1.Location = new Point(239, 22);
            numericCols1.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericCols1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericCols1.Name = "numericCols1";
            numericCols1.Size = new Size(40, 23);
            numericCols1.TabIndex = 5;
            numericCols1.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // buttonGenerate1
            // 
            buttonGenerate1.Location = new Point(285, 21);
            buttonGenerate1.Name = "buttonGenerate1";
            buttonGenerate1.Size = new Size(68, 25);
            buttonGenerate1.TabIndex = 6;
            buttonGenerate1.Text = "Створити";
            buttonGenerate1.UseVisualStyleBackColor = true;
            buttonGenerate1.Click += buttonGenerate1_Click;
            // 
            // groupBoxSettingsB
            // 
            groupBoxSettingsB.Controls.Add(labelType2);
            groupBoxSettingsB.Controls.Add(comboBoxMatrixType2);
            groupBoxSettingsB.Controls.Add(labelRows2);
            groupBoxSettingsB.Controls.Add(numericRows2);
            groupBoxSettingsB.Controls.Add(labelCols2);
            groupBoxSettingsB.Controls.Add(numericCols2);
            groupBoxSettingsB.Controls.Add(buttonGenerate2);
            groupBoxSettingsB.Location = new Point(390, 9);
            groupBoxSettingsB.Name = "groupBoxSettingsB";
            groupBoxSettingsB.Size = new Size(360, 65);
            groupBoxSettingsB.TabIndex = 1;
            groupBoxSettingsB.TabStop = false;
            groupBoxSettingsB.Text = "Налаштування матриці B";
            // 
            // labelType2
            // 
            labelType2.AutoSize = true;
            labelType2.Location = new Point(6, 25);
            labelType2.Name = "labelType2";
            labelType2.Size = new Size(30, 15);
            labelType2.TabIndex = 0;
            labelType2.Text = "Тип:";
            // 
            // comboBoxMatrixType2
            // 
            comboBoxMatrixType2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxMatrixType2.FormattingEnabled = true;
            comboBoxMatrixType2.Items.AddRange(new object[] { "Квадратна", "Прямокутна", "Одинична", "Діагональна", "Рядок-вектор", "Стовпець-вектор" });
            comboBoxMatrixType2.Location = new Point(40, 22);
            comboBoxMatrixType2.Name = "comboBoxMatrixType2";
            comboBoxMatrixType2.Size = new Size(110, 23);
            comboBoxMatrixType2.TabIndex = 1;
            comboBoxMatrixType2.SelectedIndexChanged += comboBoxMatrixType2_SelectedIndexChanged;
            // 
            // labelRows2
            // 
            labelRows2.AutoSize = true;
            labelRows2.Location = new Point(156, 25);
            labelRows2.Name = "labelRows2";
            labelRows2.Size = new Size(18, 15);
            labelRows2.TabIndex = 2;
            labelRows2.Text = "R:";
            // 
            // numericRows2
            // 
            numericRows2.Location = new Point(175, 22);
            numericRows2.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericRows2.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericRows2.Name = "numericRows2";
            numericRows2.Size = new Size(40, 23);
            numericRows2.TabIndex = 3;
            numericRows2.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // labelCols2
            // 
            labelCols2.AutoSize = true;
            labelCols2.Location = new Point(220, 25);
            labelCols2.Name = "labelCols2";
            labelCols2.Size = new Size(18, 15);
            labelCols2.TabIndex = 4;
            labelCols2.Text = "C:";
            // 
            // numericCols2
            // 
            numericCols2.Location = new Point(239, 22);
            numericCols2.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericCols2.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericCols2.Name = "numericCols2";
            numericCols2.Size = new Size(40, 23);
            numericCols2.TabIndex = 5;
            numericCols2.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // buttonGenerate2
            // 
            buttonGenerate2.Location = new Point(285, 21);
            buttonGenerate2.Name = "buttonGenerate2";
            buttonGenerate2.Size = new Size(68, 25);
            buttonGenerate2.TabIndex = 6;
            buttonGenerate2.Text = "Створити";
            buttonGenerate2.UseVisualStyleBackColor = true;
            buttonGenerate2.Click += buttonGenerate2_Click;
            // 
            // labelMatrixA
            // 
            labelMatrixA.AutoSize = true;
            labelMatrixA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelMatrixA.Location = new Point(12, 80);
            labelMatrixA.Name = "labelMatrixA";
            labelMatrixA.Size = new Size(74, 15);
            labelMatrixA.TabIndex = 2;
            labelMatrixA.Text = "Матриця A:";
            // 
            // dataGridViewA
            // 
            dataGridViewA.AllowUserToAddRows = false;
            dataGridViewA.AllowUserToDeleteRows = false;
            dataGridViewA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewA.Location = new Point(12, 98);
            dataGridViewA.Name = "dataGridViewA";
            dataGridViewA.RowHeadersWidth = 35;
            dataGridViewA.Size = new Size(360, 220);
            dataGridViewA.TabIndex = 3;
            // 
            // labelMatrixB
            // 
            labelMatrixB.AutoSize = true;
            labelMatrixB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelMatrixB.Location = new Point(390, 80);
            labelMatrixB.Name = "labelMatrixB";
            labelMatrixB.Size = new Size(73, 15);
            labelMatrixB.TabIndex = 4;
            labelMatrixB.Text = "Матриця B:";
            // 
            // dataGridViewB
            // 
            dataGridViewB.AllowUserToAddRows = false;
            dataGridViewB.AllowUserToDeleteRows = false;
            dataGridViewB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewB.Location = new Point(390, 98);
            dataGridViewB.Name = "dataGridViewB";
            dataGridViewB.RowHeadersWidth = 35;
            dataGridViewB.Size = new Size(360, 220);
            dataGridViewB.TabIndex = 5;
            // 
            // groupBoxOperations
            // 
            groupBoxOperations.Controls.Add(buttonAdd);
            groupBoxOperations.Controls.Add(buttonSubtract);
            groupBoxOperations.Controls.Add(buttonMultiply);
            groupBoxOperations.Controls.Add(labelScalar);
            groupBoxOperations.Controls.Add(numericScalar);
            groupBoxOperations.Controls.Add(buttonScalarMultiply);
            groupBoxOperations.Controls.Add(buttonTransposeA);
            groupBoxOperations.Controls.Add(buttonTransposeB);
            groupBoxOperations.Controls.Add(buttonDeterminantA);
            groupBoxOperations.Controls.Add(buttonDeterminantB);
            groupBoxOperations.Location = new Point(12, 325);
            groupBoxOperations.Name = "groupBoxOperations";
            groupBoxOperations.Size = new Size(738, 55);
            groupBoxOperations.TabIndex = 6;
            groupBoxOperations.TabStop = false;
            groupBoxOperations.Text = "Операції";
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(6, 22);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(60, 25);
            buttonAdd.TabIndex = 0;
            buttonAdd.Text = "A + B";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonSubtract
            // 
            buttonSubtract.Location = new Point(72, 22);
            buttonSubtract.Name = "buttonSubtract";
            buttonSubtract.Size = new Size(60, 25);
            buttonSubtract.TabIndex = 1;
            buttonSubtract.Text = "A − B";
            buttonSubtract.UseVisualStyleBackColor = true;
            buttonSubtract.Click += buttonSubtract_Click;
            // 
            // buttonMultiply
            // 
            buttonMultiply.Location = new Point(138, 22);
            buttonMultiply.Name = "buttonMultiply";
            buttonMultiply.Size = new Size(60, 25);
            buttonMultiply.TabIndex = 2;
            buttonMultiply.Text = "A × B";
            buttonMultiply.UseVisualStyleBackColor = true;
            buttonMultiply.Click += buttonMultiply_Click;
            // 
            // labelScalar
            // 
            labelScalar.AutoSize = true;
            labelScalar.Location = new Point(210, 27);
            labelScalar.Name = "labelScalar";
            labelScalar.Size = new Size(47, 15);
            labelScalar.TabIndex = 3;
            labelScalar.Text = "Скаляр:";
            // 
            // numericScalar
            // 
            numericScalar.DecimalPlaces = 2;
            numericScalar.Location = new Point(260, 23);
            numericScalar.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericScalar.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numericScalar.Name = "numericScalar";
            numericScalar.Size = new Size(60, 23);
            numericScalar.TabIndex = 4;
            numericScalar.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // buttonScalarMultiply
            // 
            buttonScalarMultiply.Location = new Point(326, 22);
            buttonScalarMultiply.Name = "buttonScalarMultiply";
            buttonScalarMultiply.Size = new Size(72, 25);
            buttonScalarMultiply.TabIndex = 5;
            buttonScalarMultiply.Text = "A × скал.";
            buttonScalarMultiply.UseVisualStyleBackColor = true;
            buttonScalarMultiply.Click += buttonScalarMultiply_Click;
            // 
            // buttonTransposeA
            // 
            buttonTransposeA.Location = new Point(410, 22);
            buttonTransposeA.Name = "buttonTransposeA";
            buttonTransposeA.Size = new Size(75, 25);
            buttonTransposeA.TabIndex = 6;
            buttonTransposeA.Text = "Трансп. A";
            buttonTransposeA.UseVisualStyleBackColor = true;
            buttonTransposeA.Click += buttonTransposeA_Click;
            // 
            // buttonTransposeB
            // 
            buttonTransposeB.Location = new Point(491, 22);
            buttonTransposeB.Name = "buttonTransposeB";
            buttonTransposeB.Size = new Size(75, 25);
            buttonTransposeB.TabIndex = 7;
            buttonTransposeB.Text = "Трансп. B";
            buttonTransposeB.UseVisualStyleBackColor = true;
            buttonTransposeB.Click += buttonTransposeB_Click;
            // 
            // buttonDeterminantA
            // 
            buttonDeterminantA.Location = new Point(578, 22);
            buttonDeterminantA.Name = "buttonDeterminantA";
            buttonDeterminantA.Size = new Size(75, 25);
            buttonDeterminantA.TabIndex = 8;
            buttonDeterminantA.Text = "Det(A)";
            buttonDeterminantA.UseVisualStyleBackColor = true;
            buttonDeterminantA.Click += buttonDeterminantA_Click;
            // 
            // buttonDeterminantB
            // 
            buttonDeterminantB.Location = new Point(659, 22);
            buttonDeterminantB.Name = "buttonDeterminantB";
            buttonDeterminantB.Size = new Size(72, 25);
            buttonDeterminantB.TabIndex = 9;
            buttonDeterminantB.Text = "Det(B)";
            buttonDeterminantB.UseVisualStyleBackColor = true;
            buttonDeterminantB.Click += buttonDeterminantB_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelResult.Location = new Point(12, 390);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(72, 15);
            labelResult.TabIndex = 7;
            labelResult.Text = "Результат:";
            // 
            // dataGridViewResult
            // 
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.AllowUserToDeleteRows = false;
            dataGridViewResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult.Location = new Point(12, 408);
            dataGridViewResult.Name = "dataGridViewResult";
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.RowHeadersWidth = 35;
            dataGridViewResult.Size = new Size(738, 220);
            dataGridViewResult.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(764, 641);
            Controls.Add(dataGridViewResult);
            Controls.Add(labelResult);
            Controls.Add(groupBoxOperations);
            Controls.Add(dataGridViewB);
            Controls.Add(labelMatrixB);
            Controls.Add(dataGridViewA);
            Controls.Add(labelMatrixA);
            Controls.Add(groupBoxSettingsB);
            Controls.Add(groupBoxSettingsA);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Калькулятор матриць";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericRows1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericCols1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericRows2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericCols2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericScalar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewA).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewB).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).EndInit();
            groupBoxSettingsA.ResumeLayout(false);
            groupBoxSettingsA.PerformLayout();
            groupBoxSettingsB.ResumeLayout(false);
            groupBoxSettingsB.PerformLayout();
            groupBoxOperations.ResumeLayout(false);
            groupBoxOperations.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelMatrixA;
        private Label labelMatrixB;
        private Label labelResult;
        private Label labelType1;
        private Label labelType2;
        private Label labelRows1;
        private Label labelCols1;
        private Label labelRows2;
        private Label labelCols2;
        private Label labelScalar;
        private ComboBox comboBoxMatrixType1;
        private ComboBox comboBoxMatrixType2;
        private NumericUpDown numericRows1;
        private NumericUpDown numericCols1;
        private NumericUpDown numericRows2;
        private NumericUpDown numericCols2;
        private NumericUpDown numericScalar;
        private Button buttonGenerate1;
        private Button buttonGenerate2;
        private DataGridView dataGridViewA;
        private DataGridView dataGridViewB;
        private DataGridView dataGridViewResult;
        private Button buttonAdd;
        private Button buttonSubtract;
        private Button buttonMultiply;
        private Button buttonScalarMultiply;
        private Button buttonTransposeA;
        private Button buttonTransposeB;
        private Button buttonDeterminantA;
        private Button buttonDeterminantB;
        private GroupBox groupBoxSettingsA;
        private GroupBox groupBoxSettingsB;
        private GroupBox groupBoxOperations;
    }
}
