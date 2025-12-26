namespace Lab6_WinForms
{
    partial class ArrayForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvArray = new System.Windows.Forms.DataGridView();
            this.lblSize = new System.Windows.Forms.Label();
            this.txtSize = new System.Windows.Forms.TextBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnCreateDefault = new System.Windows.Forms.Button();
            this.btnGenerateRandom = new System.Windows.Forms.Button();
            this.btnSort = new System.Windows.Forms.Button();
            this.btnFindMax = new System.Windows.Forms.Button();
            this.btnFindMin = new System.Windows.Forms.Button();
            this.btnCalculateAverage = new System.Windows.Forms.Button();
            this.lblMax = new System.Windows.Forms.Label();
            this.lblMin = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArray)).BeginInit();
            this.SuspendLayout();
            //
            // dgvArray
            //
            this.dgvArray.AllowUserToAddRows = false;
            this.dgvArray.AllowUserToDeleteRows = false;
            this.dgvArray.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArray.Location = new System.Drawing.Point(30, 30);
            this.dgvArray.Name = "dgvArray";
            this.dgvArray.RowHeadersWidth = 51;
            this.dgvArray.RowTemplate.Height = 29;
            this.dgvArray.Size = new System.Drawing.Size(740, 150);
            this.dgvArray.TabIndex = 0;
            //
            // lblSize
            //
            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(30, 200);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(83, 20);
            this.lblSize.TabIndex = 1;
            this.lblSize.Text = "Array Size:";
            //
            // txtSize
            //
            this.txtSize.Location = new System.Drawing.Point(120, 197);
            this.txtSize.Name = "txtSize";
            this.txtSize.Size = new System.Drawing.Size(100, 27);
            this.txtSize.TabIndex = 2;
            //
            // btnCreate
            //
            this.btnCreate.Location = new System.Drawing.Point(230, 195);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(150, 30);
            this.btnCreate.TabIndex = 3;
            this.btnCreate.Text = "Create Manual Size";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            //
            // btnCreateDefault
            //
            this.btnCreateDefault.Location = new System.Drawing.Point(390, 195);
            this.btnCreateDefault.Name = "btnCreateDefault";
            this.btnCreateDefault.Size = new System.Drawing.Size(180, 30);
            this.btnCreateDefault.TabIndex = 4;
            this.btnCreateDefault.Text = "Create Default Size (10)";
            this.btnCreateDefault.UseVisualStyleBackColor = true;
            this.btnCreateDefault.Click += new System.EventHandler(this.btnCreateDefault_Click);
            //
            // btnGenerateRandom
            //
            this.btnGenerateRandom.Location = new System.Drawing.Point(580, 195);
            this.btnGenerateRandom.Name = "btnGenerateRandom";
            this.btnGenerateRandom.Size = new System.Drawing.Size(190, 30);
            this.btnGenerateRandom.TabIndex = 5;
            this.btnGenerateRandom.Text = "Generate Random";
            this.btnGenerateRandom.UseVisualStyleBackColor = true;
            this.btnGenerateRandom.Click += new System.EventHandler(this.btnGenerateRandom_Click);
            //
            // btnSort
            //
            this.btnSort.Location = new System.Drawing.Point(30, 250);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(150, 30);
            this.btnSort.TabIndex = 6;
            this.btnSort.Text = "Sort";
            this.btnSort.UseVisualStyleBackColor = true;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            //
            // btnFindMax
            //
            this.btnFindMax.Location = new System.Drawing.Point(200, 250);
            this.btnFindMax.Name = "btnFindMax";
            this.btnFindMax.Size = new System.Drawing.Size(150, 30);
            this.btnFindMax.TabIndex = 7;
            this.btnFindMax.Text = "Find Max";
            this.btnFindMax.UseVisualStyleBackColor = true;
            this.btnFindMax.Click += new System.EventHandler(this.btnFindMax_Click);
            //
            // btnFindMin
            //
            this.btnFindMin.Location = new System.Drawing.Point(370, 250);
            this.btnFindMin.Name = "btnFindMin";
            this.btnFindMin.Size = new System.Drawing.Size(150, 30);
            this.btnFindMin.TabIndex = 8;
            this.btnFindMin.Text = "Find Min";
            this.btnFindMin.UseVisualStyleBackColor = true;
            this.btnFindMin.Click += new System.EventHandler(this.btnFindMin_Click);
            //
            // btnCalculateAverage
            //
            this.btnCalculateAverage.Location = new System.Drawing.Point(540, 250);
            this.btnCalculateAverage.Name = "btnCalculateAverage";
            this.btnCalculateAverage.Size = new System.Drawing.Size(150, 30);
            this.btnCalculateAverage.TabIndex = 9;
            this.btnCalculateAverage.Text = "Calculate Average";
            this.btnCalculateAverage.UseVisualStyleBackColor = true;
            this.btnCalculateAverage.Click += new System.EventHandler(this.btnCalculateAverage_Click);
            //
            // lblMax
            //
            this.lblMax.AutoSize = true;
            this.lblMax.Location = new System.Drawing.Point(30, 300);
            this.lblMax.Name = "lblMax";
            this.lblMax.Size = new System.Drawing.Size(40, 20);
            this.lblMax.TabIndex = 10;
            this.lblMax.Text = "Max:";
            //
            // lblMin
            //
            this.lblMin.AutoSize = true;
            this.lblMin.Location = new System.Drawing.Point(30, 330);
            this.lblMin.Name = "lblMin";
            this.lblMin.Size = new System.Drawing.Size(37, 20);
            this.lblMin.TabIndex = 11;
            this.lblMin.Text = "Min:";
            //
            // lblAverage
            //
            this.lblAverage.AutoSize = true;
            this.lblAverage.Location = new System.Drawing.Point(30, 360);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(68, 20);
            this.lblAverage.TabIndex = 12;
            this.lblAverage.Text = "Average:";
            //
            // ArrayForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblAverage);
            this.Controls.Add(this.lblMin);
            this.Controls.Add(this.lblMax);
            this.Controls.Add(this.btnCalculateAverage);
            this.Controls.Add(this.btnFindMin);
            this.Controls.Add(this.btnFindMax);
            this.Controls.Add(this.btnSort);
            this.Controls.Add(this.btnGenerateRandom);
            this.Controls.Add(this.btnCreateDefault);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.txtSize);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.dgvArray);
            this.Name = "ArrayForm";
            this.Text = "Array Operations";
            ((System.ComponentModel.ISupportInitialize)(this.dgvArray)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvArray;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnCreateDefault;
        private System.Windows.Forms.Button btnGenerateRandom;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.Button btnFindMax;
        private System.Windows.Forms.Button btnFindMin;
        private System.Windows.Forms.Button btnCalculateAverage;
        private System.Windows.Forms.Label lblMax;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.Label lblAverage;
    }
}
