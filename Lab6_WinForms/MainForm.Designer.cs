namespace Lab6_WinForms
{
    partial class MainForm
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
            this.btnGuessFunction = new System.Windows.Forms.Button();
            this.btnArrayOperations = new System.Windows.Forms.Button();
            this.btnGame = new System.Windows.Forms.Button();
            this.btnAbout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // btnGuessFunction
            //
            this.btnGuessFunction.Location = new System.Drawing.Point(100, 50);
            this.btnGuessFunction.Name = "btnGuessFunction";
            this.btnGuessFunction.Size = new System.Drawing.Size(200, 50);
            this.btnGuessFunction.TabIndex = 0;
            this.btnGuessFunction.Text = "Guess the Function Value";
            this.btnGuessFunction.UseVisualStyleBackColor = true;
            this.btnGuessFunction.Click += new System.EventHandler(this.btnGuessFunction_Click);
            //
            // btnArrayOperations
            //
            this.btnArrayOperations.Location = new System.Drawing.Point(100, 120);
            this.btnArrayOperations.Name = "btnArrayOperations";
            this.btnArrayOperations.Size = new System.Drawing.Size(200, 50);
            this.btnArrayOperations.TabIndex = 1;
            this.btnArrayOperations.Text = "Array Operations";
            this.btnArrayOperations.UseVisualStyleBackColor = true;
            this.btnArrayOperations.Click += new System.EventHandler(this.btnArrayOperations_Click);
            //
            // btnGame
            //
            this.btnGame.Location = new System.Drawing.Point(100, 190);
            this.btnGame.Name = "btnGame";
            this.btnGame.Size = new System.Drawing.Size(200, 50);
            this.btnGame.TabIndex = 2;
            this.btnGame.Text = "Game";
            this.btnGame.UseVisualStyleBackColor = true;
            this.btnGame.Click += new System.EventHandler(this.btnGame_Click);
            //
            // btnAbout
            //
            this.btnAbout.Location = new System.Drawing.Point(100, 260);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new System.Drawing.Size(200, 50);
            this.btnAbout.TabIndex = 3;
            this.btnAbout.Text = "About";
            this.btnAbout.UseVisualStyleBackColor = true;
            this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 360);
            this.Controls.Add(this.btnAbout);
            this.Controls.Add(this.btnGame);
            this.Controls.Add(this.btnArrayOperations);
            this.Controls.Add(this.btnGuessFunction);
            this.Name = "MainForm";
            this.Text = "Main Menu";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnGuessFunction;
        private System.Windows.Forms.Button btnArrayOperations;
        private System.Windows.Forms.Button btnGame;
        private System.Windows.Forms.Button btnAbout;
    }
}
