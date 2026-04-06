using System;
using System.Windows.Forms;

namespace KursA
{
    // ==================== ФОРМА ====================

    public partial class Form1 : Form
    {
        private string selectedTypeA = "";
        private string selectedTypeB = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxMatrixType1.SelectedIndex = 0;
            comboBoxMatrixType2.SelectedIndex = 0;
        }

        // ---------- Зміна типу матриці ----------

        private void comboBoxMatrixType1_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedTypeA = comboBoxMatrixType1.SelectedItem?.ToString() ?? "";
            AdjustDimensionControls(selectedTypeA, numericRows1, numericCols1, labelRows1, labelCols1);
            RegenerateMatrix(dataGridViewA, selectedTypeA, numericRows1, numericCols1);
        }

        private void comboBoxMatrixType2_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedTypeB = comboBoxMatrixType2.SelectedItem?.ToString() ?? "";
            AdjustDimensionControls(selectedTypeB, numericRows2, numericCols2, labelRows2, labelCols2);
            RegenerateMatrix(dataGridViewB, selectedTypeB, numericRows2, numericCols2);
        }

        private void AdjustDimensionControls(string type, NumericUpDown numRows, NumericUpDown numCols,
            Label lblRows, Label lblCols)
        {
            numRows.Enabled = true;
            numCols.Enabled = true;
            lblRows.Text = "R:";
            lblCols.Text = "C:";

            switch (type)
            {
                case "Квадратна":
                case "Одинична":
                case "Діагональна":
                    lblRows.Text = "N:";
                    lblCols.Text = "";
                    numCols.Enabled = false;
                    numCols.Value = numRows.Value;
                    break;
                case "Рядок-вектор":
                    lblRows.Text = "";
                    numRows.Enabled = false;
                    numRows.Value = 1;
                    break;
                case "Стовпець-вектор":
                    lblCols.Text = "";
                    numCols.Enabled = false;
                    numCols.Value = 1;
                    break;
            }
        }

        // ---------- Генерація таблиць ----------

        private void buttonGenerate1_Click(object sender, EventArgs e)
        {
            try
            {
                RegenerateMatrix(dataGridViewA, selectedTypeA, numericRows1, numericCols1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonGenerate2_Click(object sender, EventArgs e)
        {
            try
            {
                RegenerateMatrix(dataGridViewB, selectedTypeB, numericRows2, numericCols2);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RegenerateMatrix(DataGridView dgv, string type, NumericUpDown numRows, NumericUpDown numCols)
        {
            int rows = (int)numRows.Value;
            int cols = (int)numCols.Value;

            if (type == "Квадратна" || type == "Одинична" || type == "Діагональна")
                cols = rows;
            if (type == "Рядок-вектор")
                rows = 1;
            if (type == "Стовпець-вектор")
                cols = 1;

            BaseMatrix matrix = CreateMatrix(type, rows, cols);
            SetupDataGridView(dgv, matrix);
        }

        private BaseMatrix CreateMatrix(string type, int rows, int cols)
        {
            switch (type)
            {
                case "Квадратна":
                    return new SquareMatrix(rows);
                case "Прямокутна":
                    return new RectangularMatrix(rows, cols);
                case "Одинична":
                    return new IdentityMatrix(rows);
                case "Діагональна":
                    return new DiagonalMatrix(rows);
                case "Рядок-вектор":
                    return new RowVector(cols);
                case "Стовпець-вектор":
                    return new ColumnVector(rows);
                default:
                    return new RectangularMatrix(rows, cols);
            }
        }

        private void SetupDataGridView(DataGridView dgv, BaseMatrix matrix)
        {
            dgv.Columns.Clear();
            dgv.Rows.Clear();

            for (int j = 0; j < matrix.Cols; j++)
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                col.HeaderText = "C" + (j + 1);
                col.Width = 55;
                col.ValueType = typeof(double);
                dgv.Columns.Add(col);
            }

            for (int i = 0; i < matrix.Rows; i++)
            {
                int rowIndex = dgv.Rows.Add();
                dgv.Rows[rowIndex].HeaderCell.Value = "R" + (i + 1);
                for (int j = 0; j < matrix.Cols; j++)
                {
                    dgv.Rows[rowIndex].Cells[j].Value = matrix[i, j];
                }
            }
        }

        // ---------- Зчитування матриці з DataGridView ----------

        private BaseMatrix ReadMatrix(DataGridView dgv, string type)
        {
            int rows = dgv.Rows.Count;
            int cols = dgv.Columns.Count;

            if (rows == 0 || cols == 0)
                throw new InvalidOperationException("Спочатку створіть матрицю.");

            BaseMatrix matrix = CreateMatrix(type, rows, cols);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    object? cellValue = dgv.Rows[i].Cells[j].Value;
                    string cellStr = cellValue?.ToString() ?? "";
                    if (string.IsNullOrWhiteSpace(cellStr))
                        throw new FormatException(
                            $"Комірка [{i + 1}, {j + 1}] порожня. Введіть числове значення.");

                    if (!double.TryParse(cellStr, out double val))
                        throw new FormatException(
                            $"Комірка [{i + 1}, {j + 1}] містить некоректне значення \"{cellStr}\". Введіть число.");

                    matrix[i, j] = val;
                }
            }

            return matrix;
        }

        private void DisplayMatrix(BaseMatrix matrix, DataGridView dgv)
        {
            dgv.Columns.Clear();
            dgv.Rows.Clear();

            for (int j = 0; j < matrix.Cols; j++)
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                col.HeaderText = "C" + (j + 1);
                col.Width = 55;
                dgv.Columns.Add(col);
            }

            for (int i = 0; i < matrix.Rows; i++)
            {
                int rowIndex = dgv.Rows.Add();
                dgv.Rows[rowIndex].HeaderCell.Value = "R" + (i + 1);
                for (int j = 0; j < matrix.Cols; j++)
                {
                    dgv.Rows[rowIndex].Cells[j].Value = Math.Round(matrix[i, j], 4);
                }
            }
        }

        // ---------- Операції ----------

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                BaseMatrix a = ReadMatrix(dataGridViewA, selectedTypeA);
                BaseMatrix b = ReadMatrix(dataGridViewB, selectedTypeB);
                BaseMatrix result = a + b;
                DisplayMatrix(result, dataGridViewResult);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSubtract_Click(object sender, EventArgs e)
        {
            try
            {
                BaseMatrix a = ReadMatrix(dataGridViewA, selectedTypeA);
                BaseMatrix b = ReadMatrix(dataGridViewB, selectedTypeB);
                BaseMatrix result = a - b;
                DisplayMatrix(result, dataGridViewResult);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonMultiply_Click(object sender, EventArgs e)
        {
            try
            {
                BaseMatrix a = ReadMatrix(dataGridViewA, selectedTypeA);
                BaseMatrix b = ReadMatrix(dataGridViewB, selectedTypeB);
                BaseMatrix result = a * b;
                DisplayMatrix(result, dataGridViewResult);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonScalarMultiply_Click(object sender, EventArgs e)
        {
            try
            {
                BaseMatrix a = ReadMatrix(dataGridViewA, selectedTypeA);
                double scalar = (double)numericScalar.Value;
                BaseMatrix result = a * scalar;
                DisplayMatrix(result, dataGridViewResult);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonTransposeA_Click(object sender, EventArgs e)
        {
            try
            {
                BaseMatrix a = ReadMatrix(dataGridViewA, selectedTypeA);
                RectangularMatrix rect = new RectangularMatrix(a.Rows, a.Cols);
                for (int i = 0; i < a.Rows; i++)
                    for (int j = 0; j < a.Cols; j++)
                        rect[i, j] = a[i, j];
                RectangularMatrix result = rect.Transpose();
                DisplayMatrix(result, dataGridViewResult);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonTransposeB_Click(object sender, EventArgs e)
        {
            try
            {
                BaseMatrix b = ReadMatrix(dataGridViewB, selectedTypeB);
                RectangularMatrix rect = new RectangularMatrix(b.Rows, b.Cols);
                for (int i = 0; i < b.Rows; i++)
                    for (int j = 0; j < b.Cols; j++)
                        rect[i, j] = b[i, j];
                RectangularMatrix result = rect.Transpose();
                DisplayMatrix(result, dataGridViewResult);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeterminantA_Click(object sender, EventArgs e)
        {
            try
            {
                BaseMatrix a = ReadMatrix(dataGridViewA, selectedTypeA);
                if (a.Rows != a.Cols)
                    throw new InvalidOperationException("Визначник можна обчислити лише для квадратної матриці.");

                SquareMatrix sq = new SquareMatrix(a.Rows);
                for (int i = 0; i < a.Rows; i++)
                    for (int j = 0; j < a.Cols; j++)
                        sq[i, j] = a[i, j];

                double det = sq.Determinant();
                MessageBox.Show($"Визначник матриці A = {Math.Round(det, 4)}", "Результат",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeterminantB_Click(object sender, EventArgs e)
        {
            try
            {
                BaseMatrix b = ReadMatrix(dataGridViewB, selectedTypeB);
                if (b.Rows != b.Cols)
                    throw new InvalidOperationException("Визначник можна обчислити лише для квадратної матриці.");

                SquareMatrix sq = new SquareMatrix(b.Rows);
                for (int i = 0; i < b.Rows; i++)
                    for (int j = 0; j < b.Cols; j++)
                        sq[i, j] = b[i, j];

                double det = sq.Determinant();
                MessageBox.Show($"Визначник матриці B = {Math.Round(det, 4)}", "Результат",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // ==================== ПОКОЛІННЯ 1: Базовий рівень ====================

    public abstract class BaseMatrix
    {
        public int Rows { get; protected set; }
        public int Cols { get; protected set; }
        protected double[,] data;

        protected BaseMatrix(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            data = new double[rows, cols];
        }

        public virtual void FillZeros()
        {
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    data[i, j] = 0;
        }

        public virtual double this[int row, int col]
        {
            get { return data[row, col]; }
            set { data[row, col] = value; }
        }

        public static BaseMatrix operator +(BaseMatrix a, BaseMatrix b)
        {
            if (a.Rows != b.Rows || a.Cols != b.Cols)
                throw new InvalidOperationException("Розмірності матриць не збігаються для додавання.");

            RectangularMatrix result = new RectangularMatrix(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < a.Cols; j++)
                    result[i, j] = a[i, j] + b[i, j];
            return result;
        }

        public static BaseMatrix operator -(BaseMatrix a, BaseMatrix b)
        {
            if (a.Rows != b.Rows || a.Cols != b.Cols)
                throw new InvalidOperationException("Розмірності матриць не збігаються для віднімання.");

            RectangularMatrix result = new RectangularMatrix(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < a.Cols; j++)
                    result[i, j] = a[i, j] - b[i, j];
            return result;
        }

        public static BaseMatrix operator *(BaseMatrix a, BaseMatrix b)
        {
            if (a.Cols != b.Rows)
                throw new InvalidOperationException(
                    "Кількість стовпців першої матриці має дорівнювати кількості рядків другої.");

            RectangularMatrix result = new RectangularMatrix(a.Rows, b.Cols);
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < b.Cols; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < a.Cols; k++)
                        sum += a[i, k] * b[k, j];
                    result[i, j] = sum;
                }
            return result;
        }

        public static BaseMatrix operator *(BaseMatrix a, double scalar)
        {
            RectangularMatrix result = new RectangularMatrix(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
                for (int j = 0; j < a.Cols; j++)
                    result[i, j] = a[i, j] * scalar;
            return result;
        }
    }

    // ==================== ПОКОЛІННЯ 2: Розділення за формою ====================

    public class SquareMatrix : BaseMatrix
    {
        public SquareMatrix(int size) : base(size, size)
        {
        }

        public double Determinant()
        {
            if (Rows == 1)
                return this[0, 0];
            if (Rows == 2)
                return this[0, 0] * this[1, 1] - this[0, 1] * this[1, 0];

            double det = 0;
            for (int j = 0; j < Cols; j++)
            {
                double[,] minor = new double[Rows - 1, Cols - 1];
                for (int mi = 1; mi < Rows; mi++)
                {
                    int mcol = 0;
                    for (int mj = 0; mj < Cols; mj++)
                    {
                        if (mj == j) continue;
                        minor[mi - 1, mcol] = this[mi, mj];
                        mcol++;
                    }
                }

                SquareMatrix minorMatrix = new SquareMatrix(Rows - 1);
                for (int mi = 0; mi < Rows - 1; mi++)
                    for (int mj = 0; mj < Cols - 1; mj++)
                        minorMatrix[mi, mj] = minor[mi, mj];

                det += (j % 2 == 0 ? 1 : -1) * this[0, j] * minorMatrix.Determinant();
            }
            return det;
        }
    }

    public class RectangularMatrix : BaseMatrix
    {
        public RectangularMatrix(int rows, int cols) : base(rows, cols)
        {
        }

        public RectangularMatrix Transpose()
        {
            RectangularMatrix result = new RectangularMatrix(Cols, Rows);
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    result[j, i] = this[i, j];
            return result;
        }
    }

    // ==================== ПОКОЛІННЯ 3: Специфічні реалізації ====================

    public class IdentityMatrix : SquareMatrix
    {
        public IdentityMatrix(int size) : base(size)
        {
            for (int i = 0; i < size; i++)
                base[i, i] = 1;
        }

        public override double this[int row, int col]
        {
            get { return row == col ? 1 : 0; }
            set
            {
                if (row == col && value != 1)
                    throw new InvalidOperationException(
                        $"Одинична матриця: елемент [{row + 1}, {col + 1}] має бути 1.");
                if (row != col && value != 0)
                    throw new InvalidOperationException(
                        $"Одинична матриця: елемент [{row + 1}, {col + 1}] має бути 0.");
            }
        }
    }

    public class DiagonalMatrix : SquareMatrix
    {
        public DiagonalMatrix(int size) : base(size)
        {
        }

        public override double this[int row, int col]
        {
            get
            {
                if (row != col) return 0;
                return base[row, col];
            }
            set
            {
                if (row == col)
                    base[row, col] = value;
                else if (value != 0)
                    throw new InvalidOperationException(
                        $"Діагональна матриця: елемент [{row + 1}, {col + 1}] може бути лише 0.");
            }
        }
    }

    public class RowVector : RectangularMatrix
    {
        public RowVector(int cols) : base(1, cols)
        {
        }
    }

    public class ColumnVector : RectangularMatrix
    {
        public ColumnVector(int rows) : base(rows, 1)
        {
        }
    }
}
