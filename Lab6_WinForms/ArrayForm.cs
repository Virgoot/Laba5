using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Lab6_WinForms
{
    public partial class ArrayForm : Form
    {
        private ArrayProcessor _arrayProcessor;
        private readonly InputValidator _validator;

        public ArrayForm()
        {
            InitializeComponent();
            _validator = new InputValidator();
            // Initially disable buttons that require an array
            ToggleArrayButtons(false);
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (_validator.IsValidInt(txtSize.Text, out int size) && size > 0)
            {
                InitializeArray(size);
            }
            else
            {
                MessageBox.Show("Please enter a valid positive integer for the size.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCreateDefault_Click(object sender, EventArgs e)
        {
            InitializeArray(10); // Default size of 10
        }

        private void btnGenerateRandom_Click(object sender, EventArgs e)
        {
            _arrayProcessor.GenerateRandomValues();
            UpdateDataGridView();
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            ReadDgvToArray();
            _arrayProcessor.Sort();
            UpdateDataGridView();
        }

        private void btnFindMax_Click(object sender, EventArgs e)
        {
            ReadDgvToArray();
            int max = _arrayProcessor.FindMax(out int maxIndex);
            lblMax.Text = $"Max: {max}";
            HighlightCells(max, Color.LightGreen);
        }

        private void btnFindMin_Click(object sender, EventArgs e)
        {
            ReadDgvToArray();
            int min = _arrayProcessor.FindMin(out int minIndex);
            lblMin.Text = $"Min: {min}";
            HighlightCells(min, Color.LightCoral);
        }

        private void btnCalculateAverage_Click(object sender, EventArgs e)
        {
            ReadDgvToArray();
            double average = _arrayProcessor.CalculateAverage();
            lblAverage.Text = $"Average: {average:F2}";
        }

        private void InitializeArray(int size)
        {
            _arrayProcessor = new ArrayProcessor(size);
            UpdateDataGridView();
            ToggleArrayButtons(true);
        }

        private void UpdateDataGridView()
        {
            ClearHighlights();
            DataTable dt = new DataTable();
            dt.Columns.Add("Index");
            dt.Columns.Add("Value");

            for (int i = 0; i < _arrayProcessor.Array.Length; i++)
            {
                dt.Rows.Add(i, _arrayProcessor.Array[i]);
            }

            dgvArray.DataSource = dt;
            dgvArray.Columns["Index"].ReadOnly = true;
            lblMax.Text = "Max:";
            lblMin.Text = "Min:";
            lblAverage.Text = "Average:";
        }

        private void ReadDgvToArray()
        {
            for (int i = 0; i < dgvArray.Rows.Count; i++)
            {
                if (_validator.IsValidInt(dgvArray.Rows[i].Cells["Value"].Value.ToString(), out int value))
                {
                    _arrayProcessor.Array[i] = value;
                }
                else
                {
                    MessageBox.Show($"Invalid value at index {i}. Please enter a valid integer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // Revert to original value
                    dgvArray.Rows[i].Cells["Value"].Value = _arrayProcessor.Array[i];
                    return;
                }
            }
        }

        private void HighlightCells(int valueToHighlight, Color color)
        {
            ClearHighlights();
            for (int i = 0; i < dgvArray.Rows.Count; i++)
            {
                if (Convert.ToInt32(dgvArray.Rows[i].Cells["Value"].Value) == valueToHighlight)
                {
                    dgvArray.Rows[i].Cells["Value"].Style.BackColor = color;
                }
            }
        }

        private void ClearHighlights()
        {
            foreach (DataGridViewRow row in dgvArray.Rows)
            {
                row.Cells["Value"].Style.BackColor = Color.White;
            }
        }

        private void ToggleArrayButtons(bool enabled)
        {
            btnGenerateRandom.Enabled = enabled;
            btnSort.Enabled = enabled;
            btnFindMax.Enabled = enabled;
            btnFindMin.Enabled = enabled;
            btnCalculateAverage.Enabled = enabled;
        }
    }
}
