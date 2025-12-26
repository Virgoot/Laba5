using System;

/// <summary>
/// Класс, содержащий реализацию шахматной игры
/// </summary>
public class ChessGame
{
    /// <summary>
    /// Размер шахматной доски
    /// </summary>
    public const int BoardSize = 8;

    /// <summary>
    /// Символ белой клетки
    /// </summary>
    public const char WhiteCell = '█';

    /// <summary>
    /// Символ черной клетки
    /// </summary>
    public const char BlackCell = '░';

    private Piece[,] board;
    private bool whiteTurn;

    /// <summary>
    /// Инициализирует новую шахматную игру
    /// </summary>
    public ChessGame()
    {
        board = CreateBoard();
        whiteTurn = true;
    }

    /// <summary>
    /// Запускает шахматную игру
    /// </summary>
    public void Play()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            DrawBoard();

            string currentColor = whiteTurn ? "White" : "Black";
            string opponentColor = whiteTurn ? "Black" : "White";

            string start = InputValidator.GetChessCell($"{currentColor} ходят. Укажите фигуру (например A2): ");
            string end = InputValidator.GetChessCell("Укажите куда хотите походить (например A4): ");

            int startRow = 8 - int.Parse(start[1].ToString());
            int startCol = start[0] - 'A';
            int endRow = 8 - int.Parse(end[1].ToString());
            int endCol = end[0] - 'A';

            Piece selected = board[startRow, startCol];

            if (!CheckMove(selected, currentColor, start, end))
            {
                Console.WriteLine("Некорректный ход! Попробуйте снова.");
                continue;
            }

            // Сохраняем состояние для возможного отката
            Piece backup = board[endRow, endCol];
            board[endRow, endCol] = board[startRow, startCol];
            board[startRow, startCol] = null;

            if (IsKingChecked(currentColor))
            {
                Console.WriteLine("НЕЛЬЗЯ так ходить — ваш король будет под шахом!");
                board[startRow, startCol] = board[endRow, endCol];
                board[endRow, endCol] = backup;
                continue;
            }

            if (IsKingChecked(opponentColor))
            {
                Console.WriteLine($"{opponentColor} под шахом!");
            }

            if (IsCheckmate(opponentColor))
            {
                DrawBoard();
                Console.WriteLine($"МАТ! {currentColor} победили!");
                break;
            }

            whiteTurn = !whiteTurn;
        }
    }

    /// <summary>
    /// Создает начальную расстановку фигур на доске
    /// </summary>
    /// <returns>Двумерный массив фигур</returns>
    private Piece[,] CreateBoard()
    {
        Piece[,] board = new Piece[BoardSize, BoardSize];

        // Белые фигуры
        board[7, 0] = board[7, 7] = new Rook("White");
        board[7, 1] = board[7, 6] = new Knight("White");
        board[7, 2] = board[7, 5] = new Bishop("White");
        board[7, 3] = new Queen("White");
        board[7, 4] = new King("White");
        for (int i = 0; i < BoardSize; i++) board[6, i] = new Pawn("White");

        // Черные фигуры
        board[0, 0] = board[0, 7] = new Rook("Black");
        board[0, 1] = board[0, 6] = new Knight("Black");
        board[0, 2] = board[0, 5] = new Bishop("Black");
        board[0, 3] = new Queen("Black");
        board[0, 4] = new King("Black");
        for (int i = 0; i < BoardSize; i++) board[1, i] = new Pawn("Black");

        // Пустые клетки
        for (int r = 2; r < 6; r++)
            for (int c = 0; c < BoardSize; c++)
                board[r, c] = null;

        return board;
    }

    /// <summary>
    /// Отображает шахматную доску в консоли
    /// </summary>
    private void DrawBoard()
    {
        Console.WriteLine("===============================================================\n");

        for (int i = 0; i < BoardSize; i++)
        {
            for (int h = 0; h < 3; h++)
            {
                if (h == 1)
                {
                    Console.Write($"{8 - i}  ");
                }
                else
                {
                    Console.Write("   ");
                }

                for (int j = 0; j < BoardSize; j++)
                {
                    if ((i + j) % 2 == 0)
                        Console.BackgroundColor = ConsoleColor.White;
                    else
                        Console.BackgroundColor = ConsoleColor.DarkGray;

                    if (h == 1)
                    {
                        Piece piece = board[i, j];
                        if (piece != null)
                        {
                            Console.Write($"   {piece.Symbol}   ");
                        }
                        else
                        {
                            Console.Write("       ");
                        }
                    }
                    else
                    {
                        Console.Write("       ");
                    }
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }

        Console.WriteLine();
        Console.Write("      A      B      C      D      E      F      G      H");
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("===============================================================\n");
        Console.ResetColor();
    }

    /// <summary>
    /// Проверяет корректность хода
    /// </summary>
    /// <param name="selected">Выбранная фигура</param>
    /// <param name="currentColor">Текущий цвет игрока</param>
    /// <param name="start">Начальная позиция</param>
    /// <param name="end">Конечная позиция</param>
    /// <returns>true если ход корректен, иначе false</returns>
    private bool CheckMove(Piece selected, string currentColor, string start, string end)
    {
        if (selected == null)
        {
            Console.WriteLine("В этой клетке нет фигуры!");
            return false;
        }
        if (selected.Color != currentColor)
        {
            Console.WriteLine("Вы не можете ходить чужой фигурой!");
            return false;
        }
        if (!selected.CanMove(start, end, board))
        {
            Console.WriteLine("Фигура не может так ходить!");
            return false;
        }
        return true;
    }

    /// <summary>
    /// Проверяет, находится ли король под шахом
    /// </summary>
    /// <param name="color">Цвет короля</param>
    /// <returns>true если король под шахом, иначе false</returns>
    private bool IsKingChecked(string color)
    {
        var kingPos = FindKing(color);
        if (kingPos == null) return false;

        int kingRow = kingPos.Value.row;
        int kingCol = kingPos.Value.col;

        string enemy = color == "White" ? "Black" : "White";

        for (int r = 0; r < BoardSize; r++)
        {
            for (int c = 0; c < BoardSize; c++)
            {
                Piece piece = board[r, c];
                if (piece != null && piece.Color == enemy)
                {
                    string start = $"{(char)('A' + c)}{8 - r}";
                    string end = $"{(char)('A' + kingCol)}{8 - kingRow}";

                    if (piece.CanMove(start, end, board))
                        return true;
                }
            }
        }
        return false;
    }

    /// <summary>
    /// Проверяет, является ли позиция матом
    /// </summary>
    /// <param name="color">Цвет игрока</param>
    /// <returns>true если мат, иначе false</returns>
    private bool IsCheckmate(string color)
    {
        if (!IsKingChecked(color)) return false;

        for (int r = 0; r < BoardSize; r++)
        {
            for (int c = 0; c < BoardSize; c++)
            {
                Piece piece = board[r, c];
                if (piece == null || piece.Color != color) continue;

                string start = $"{(char)('A' + c)}{8 - r}";

                for (int rr = 0; rr < BoardSize; rr++)
                {
                    for (int cc = 0; cc < BoardSize; cc++)
                    {
                        string end = $"{(char)('A' + cc)}{8 - rr}";

                        if (!piece.CanMove(start, end, board)) continue;

                        Piece[,] clone = (Piece[,])board.Clone();
                        clone[rr, cc] = clone[r, c];
                        clone[r, c] = null;

                        ChessGame tempGame = new ChessGame();
                        tempGame.board = clone;
                        
                        if (!tempGame.IsKingChecked(color))
                            return false;
                    }
                }
            }
        }
        return true;
    }

    /// <summary>
    /// Находит позицию короля на доске
    /// </summary>
    /// <param name="color">Цвет короля</param>
    /// <returns>Позиция короля или null если не найден</returns>
    private (int row, int col)? FindKing(string color)
    {
        for (int r = 0; r < BoardSize; r++)
        {
            for (int c = 0; c < BoardSize; c++)
            {
                if (board[r, c] != null &&
                    board[r, c].Type == Pieces.King &&
                    board[r, c].Color == color)
                {
                    return (r, c);
                }
            }
        }
        return null;
    }
}