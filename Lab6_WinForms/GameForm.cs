using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab6_WinForms
{
    public partial class GameForm : Form
    {
        private readonly TicTacToeGame _game;
        private bool _isGameOver;

        public GameForm()
        {
            InitializeComponent();
            _game = new TicTacToeGame();
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            InitializeGameBoard();
            StartNewGame();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void dgvGameBoard_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_isGameOver || e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (_game.MakeMove(e.RowIndex, e.ColumnIndex))
            {
                dgvGameBoard.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = _game.CurrentPlayer.ToString();

                Player winner = _game.CheckForWinner();
                if (winner != Player.None)
                {
                    lblStatus.Text = $"{winner} wins!";
                    _isGameOver = true;
                }
                else if (_game.TurnCount == 9)
                {
                    lblStatus.Text = "It's a draw!";
                    _isGameOver = true;
                }
                else
                {
                    _game.SwitchPlayer();
                    lblStatus.Text = $"Player {_game.CurrentPlayer}'s turn";
                }
            }
        }

        private void InitializeGameBoard()
        {
            dgvGameBoard.ColumnCount = 3;
            dgvGameBoard.RowCount = 3;

            for (int i = 0; i < 3; i++)
            {
                dgvGameBoard.Columns[i].Width = 100;
                dgvGameBoard.Rows[i].Height = 100;
            }

            dgvGameBoard.DefaultCellStyle.Font = new Font("Arial", 24, FontStyle.Bold);
            dgvGameBoard.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void StartNewGame()
        {
            _game.Reset();
            _isGameOver = false;
            lblStatus.Text = $"Player {_game.CurrentPlayer}'s turn";

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    dgvGameBoard.Rows[i].Cells[j].Value = "";
                }
            }
        }
    }
}
