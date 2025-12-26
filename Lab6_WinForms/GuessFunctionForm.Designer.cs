namespace Lab6_WinForms
{
    partial class GuessFunctionForm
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
            this.lblFormula = new System.Windows.Forms.Label();
            this.lblX = new System.Windows.Forms.Label();
            this.txtX = new System.Windows.Forms.TextBox();
            this.lblAttempts = new System.Windows.Forms.Label();
            this.txtAttempts = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.lblGuess = new System.Windows.Forms.Label();
            this.txtGuess = new System.Windows.Forms.TextBox();
            this.btnGuess = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblFormula
            //
            this.lblFormula.AutoSize = true;
            this.lblFormula.Location = new System.Drawing.Point(50, 30);
            this.lblFormula.Name = "lblFormula";
            this.lblFormula.Size = new System.Drawing.Size(70, 20);
            this.lblFormula.TabIndex = 0;
            this.lblFormula.Text = "Formula:";
            //
            // lblX
            //
            this.lblX.AutoSize = true;
            this.lblX.Location = new System.Drawing.Point(50, 70);
            this.lblX.Name = "lblX";
            this.lblX.Size = new System.Drawing.Size(21, 20);
            this.lblX.TabIndex = 1;
            this.lblX.Text = "X:";
            //
            // txtX
            //
            this.txtX.Location = new System.Drawing.Point(150, 67);
            this.txtX.Name = "txtX";
            this.txtX.ReadOnly = true;
            this.txtX.Size = new System.Drawing.Size(125, 27);
            this.txtX.TabIndex = 2;
            //
            // lblAttempts
            //
            this.lblAttempts.AutoSize = true;
            this.lblAttempts.Location = new System.Drawing.Point(50, 110);
            this.lblAttempts.Name = "lblAttempts";
            this.lblAttempts.Size = new System.Drawing.Size(74, 20);
            this.lblAttempts.TabIndex = 3;
            this.lblAttempts.Text = "Attempts:";
            //
            // txtAttempts
            //
            this.txtAttempts.Location = new System.Drawing.Point(150, 107);
            this.txtAttempts.Name = "txtAttempts";
            this.txtAttempts.Size = new System.Drawing.Size(125, 27);
            this.txtAttempts.TabIndex = 4;
            this.txtAttempts.Text = "5";
            //
            // btnStart
            //
            this.btnStart.Location = new System.Drawing.Point(50, 150);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(225, 30);
            this.btnStart.TabIndex = 5;
            this.btnStart.Text = "Start Game";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            //
            // lblGuess
            //
            this.lblGuess.AutoSize = true;
            this.lblGuess.Location = new System.Drawing.Point(50, 200);
            this.lblGuess.Name = "lblGuess";
            this.lblGuess.Size = new System.Drawing.Size(89, 20);
            this.lblGuess.TabIndex = 6;
            this.lblGuess.Text = "Your Guess:";
            //
            // txtGuess
            //
            this.txtGuess.Location = new System.Drawing.Point(150, 197);
            this.txtGuess.Name = "txtGuess";
            this.txtGuess.Size = new System.Drawing.Size(125, 27);
            this.txtGuess.TabIndex = 7;
            //
            // btnGuess
            //
            this.btnGuess.Enabled = false;
            this.btnGuess.Location = new System.Drawing.Point(50, 240);
            this.btnGuess.Name = "btnGuess";
            this.btnGuess.Size = new System.Drawing.Size(225, 30);
            this.btnGuess.TabIndex = 8;
            this.btnGuess.Text = "Guess";
            this.btnGuess.UseVisualStyleBackColor = true;
            this.btnGuess.Click += new System.EventHandler(this.btnGuess_Click);
            //
            // lblResult
            //
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(50, 290);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(52, 20);
            this.lblResult.TabIndex = 9;
            this.lblResult.Text = "Result:";
            //
            // lblTime
            //
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(50, 330);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(45, 20);
            this.lblTime.TabIndex = 10;
            this.lblTime.Text = "Time:";
            //
            // GuessFunctionForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(350, 400);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnGuess);
            this.Controls.Add(this.txtGuess);
            this.Controls.Add(this.lblGuess);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.txtAttempts);
            this.Controls.Add(this.lblAttempts);
            this.Controls.Add(this.txtX);
            this.Controls.Add(this.lblX);
            this.Controls.Add(this.lblFormula);
            this.Name = "GuessFunctionForm";
            this.Text = "Guess the Function Value";
            this.Load += new System.EventHandler(this.GuessFunctionForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFormula;
        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.Label lblAttempts;
        private System.Windows.Forms.TextBox txtAttempts;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label lblGuess;
        private System.Windows.Forms.TextBox txtGuess;
        private System.Windows.Forms.Button btnGuess;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblTime;
    }
}
