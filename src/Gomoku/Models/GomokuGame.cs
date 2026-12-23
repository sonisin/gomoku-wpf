using System.Collections.Generic;

namespace Gomoku.Models
{
    /// <summary>
    /// Contains the rules and state of a 15-by-15 Gomoku game.
    /// This class is independent of WPF.
    /// </summary>
    public sealed class GomokuGame
    {
        public const int BoardSize = 15;

        private static readonly int[,] Directions =
        {
            { 0, 1 },
            { 1, 0 },
            { 1, 1 },
            { 1, -1 }
        };

        private static readonly IReadOnlyList<BoardPosition> NoWinningLine =
            new BoardPosition[0];

        private readonly Stone[,] _board = new Stone[BoardSize, BoardSize];
        private readonly List<BoardPosition> _moves = new List<BoardPosition>();

        public GomokuGame()
        {
            Restart();
        }

        public Stone CurrentPlayer { get; private set; }

        public GameStatus Status { get; private set; }

        public IReadOnlyList<BoardPosition> WinningLine { get; private set; }

        public int MoveCount
        {
            get { return _moves.Count; }
        }

        public BoardPosition? LastMove
        {
            get
            {
                return _moves.Count == 0
                    ? (BoardPosition?)null
                    : _moves[_moves.Count - 1];
            }
        }

        public Stone GetStone(int row, int column)
        {
            if (!IsInsideBoard(row, column))
            {
                throw new System.ArgumentOutOfRangeException("row", "Board position is outside the board.");
            }

            return _board[row, column];
        }

        public bool IsInsideBoard(int row, int column)
        {
            return row >= 0 && row < BoardSize &&
                   column >= 0 && column < BoardSize;
        }

        public bool TryPlaceStone(int row, int column)
        {
            if (Status != GameStatus.Playing ||
                !IsInsideBoard(row, column) ||
                _board[row, column] != Stone.Empty)
            {
                return false;
            }

            Stone player = CurrentPlayer;
            _board[row, column] = player;
            _moves.Add(new BoardPosition(row, column));

            IReadOnlyList<BoardPosition> winningLine;
            if (TryFindWinningLine(row, column, player, out winningLine))
            {
                WinningLine = winningLine;
                Status = player == Stone.Black ? GameStatus.BlackWon : GameStatus.WhiteWon;
                return true;
            }

            if (_moves.Count == BoardSize * BoardSize)
            {
                Status = GameStatus.Draw;
            }
            else
            {
                CurrentPlayer = GetOpponent(player);
            }

            return true;
        }

        public bool TryUndo()
        {
            if (_moves.Count == 0)
            {
                return false;
            }

            int lastIndex = _moves.Count - 1;
            BoardPosition lastMove = _moves[lastIndex];
            _moves.RemoveAt(lastIndex);
            _board[lastMove.Row, lastMove.Column] = Stone.Empty;

            Status = GameStatus.Playing;
            WinningLine = NoWinningLine;
            CurrentPlayer = _moves.Count % 2 == 0 ? Stone.Black : Stone.White;
            return true;
        }

        public void Restart()
        {
            for (int row = 0; row < BoardSize; row++)
            {
                for (int column = 0; column < BoardSize; column++)
                {
                    _board[row, column] = Stone.Empty;
                }
            }

            _moves.Clear();
            CurrentPlayer = Stone.Black;
            Status = GameStatus.Playing;
            WinningLine = NoWinningLine;
        }

        private bool TryFindWinningLine(
            int row,
            int column,
            Stone player,
            out IReadOnlyList<BoardPosition> winningLine)
        {
            for (int directionIndex = 0; directionIndex < Directions.GetLength(0); directionIndex++)
            {
                int rowDelta = Directions[directionIndex, 0];
                int columnDelta = Directions[directionIndex, 1];
                var line = new List<BoardPosition>();

                int currentRow = row - rowDelta;
                int currentColumn = column - columnDelta;

                while (IsInsideBoard(currentRow, currentColumn) &&
                       _board[currentRow, currentColumn] == player)
                {
                    line.Add(new BoardPosition(currentRow, currentColumn));
                    currentRow -= rowDelta;
                    currentColumn -= columnDelta;
                }

                line.Reverse();
                line.Add(new BoardPosition(row, column));

                currentRow = row + rowDelta;
                currentColumn = column + columnDelta;

                while (IsInsideBoard(currentRow, currentColumn) &&
                       _board[currentRow, currentColumn] == player)
                {
                    line.Add(new BoardPosition(currentRow, currentColumn));
                    currentRow += rowDelta;
                    currentColumn += columnDelta;
                }

                // Free-style Gomoku: an unbroken line of five or more stones wins.
                if (line.Count >= 5)
                {
                    winningLine = line;
                    return true;
                }
            }

            winningLine = null;
            return false;
        }

        private static Stone GetOpponent(Stone player)
        {
            return player == Stone.Black ? Stone.White : Stone.Black;
        }
    }
}
