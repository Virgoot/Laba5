namespace Lab6_WinForms
{
    partial class GameForm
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
            this.dgvGameBoard = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnNewGame = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGameBoard)).BeginInit();
            this.SuspendLayout();
            //
            // dgvGameBoard
            //
            this.dgvGameBoard.AllowUserToAddRows = false;
            this.dgvGameBoard.AllowUserToDeleteRows = false;
            this.dgvGameBoard.AllowUserToResizeColumns = false;
            this.dgvGameBoard.AllowUserToResizeRows = false;
            this.dgvGameBoard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGameBoard.ColumnHeadersVisible = false;
            this.dgvGameBoard.Location = new System.Drawing.Point(50, 50);
            this.dgvGameBoard.MultiSelect = false;
            this.dgvGameBoard.Name = "dgvGameBoard";
            this.dgvGameBoard.ReadOnly = true;
            this.dgvGameBoard.RowHeadersVisible = false;
            this.dgvGameBoard.RowHeadersWidth = 51;
            this.dgvGameBoard.RowTemplate.Height = 29;
            this.dgvGameBoard.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dgvGameBoard.Size = new System.Drawing.Size(303, 303);
            this.dgvGameBoard.TabIndex = 0;
            this.dgvGameBoard.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGameBoard_CellClick);
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblStatus.Location = new System.Drawing.Point(50, 10);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(138, 28);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Player X\'s turn";
            //
            // btnNewGame
            //
            this.btnNewGame.Location = new System.Drawing.Point(50, 370);
            this.btnNewGame.Name = "btnNewGame";
            this.btnNewGame.Size = new System.Drawing.Size(303, 40);
            this.btnNewGame.TabIndex = 2;
            this.btnNewGame.Text = "New Game";
            this.btnNewGame.UseVisualStyleBackColor = true;
            this.btnNewGame.Click += new System.EventHandler(this.btnNewGame_Click);
            //
            // GameForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 430);
            this.Controls.Add(this.btnNewGame);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.dgvGameBoard);
            this.Name = "GameForm";
            this.Text = "Tic-Tac-Toe";
            this.Load += new System.EventHandler(this.GameForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGameBoard)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvGameBoard;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnNewGame;
    }
}
