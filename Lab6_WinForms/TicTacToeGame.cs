namespace Lab6_WinForms
{
    public enum Player { None, X, O }

    public class TicTacToeGame
    {
        private readonly Player[,] _board;
        public Player CurrentPlayer { get; private set; }
        public int TurnCount { get; private set; }

        public TicTacToeGame()
        {
            _board = new Player[3, 3];
            Reset();
        }

        public void Reset()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _board[i, j] = Player.None;
                }
            }
            CurrentPlayer = Player.X;
            TurnCount = 0;
        }

        public bool MakeMove(int row, int col)
        {
            if (row < 0 || row >= 3 || col < 0 || col >= 3 || _board[row, col] != Player.None)
            {
                return false; // Invalid move
            }

            _board[row, col] = CurrentPlayer;
            TurnCount++;
            return true;
        }

        public void SwitchPlayer()
        {
            CurrentPlayer = (CurrentPlayer == Player.X) ? Player.O : Player.X;
        }

        public Player CheckForWinner()
        {
            // Check rows
            for (int i = 0; i < 3; i++)
            {
                if (_board[i, 0] != Player.None && _board[i, 0] == _board[i, 1] && _board[i, 1] == _board[i, 2])
                    return _board[i, 0];
            }

            // Check columns
            for (int j = 0; j < 3; j++)
            {
                if (_board[0, j] != Player.None && _board[0, j] == _board[1, j] && _board[1, j] == _board[2, j])
                    return _board[0, j];
            }

            // Check diagonals
            if (_board[0, 0] != Player.None && _board[0, 0] == _board[1, 1] && _board[1, 1] == _board[2, 2])
                return _board[0, 0];
            if (_board[0, 2] != Player.None && _board[0, 2] == _board[1, 1] && _board[1, 1] == _board[2, 0])
                return _board[0, 2];

            return Player.None; // No winner yet
        }
    }
}
