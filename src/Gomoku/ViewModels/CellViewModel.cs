using Gomoku.Models;

namespace Gomoku.ViewModels
{
    public sealed class CellViewModel : ViewModelBase
    {
        private Stone _stone;
        private bool _isWinningStone;
        private bool _isLastMove;

        public CellViewModel(int row, int column)
        {
            Row = row;
            Column = column;
            AutomationId = "Cell_" + row + "_" + column;
            IsStarPoint = IsBoardStarPoint(row, column);
        }

        public int Row { get; }

        public int Column { get; }

        public string AutomationId { get; }

        public bool IsStarPoint { get; }

        public Stone Stone
        {
            get { return _stone; }
            private set
            {
                if (SetProperty(ref _stone, value))
                {
                    OnPropertyChanged(nameof(AccessibilityLabel));
                }
            }
        }

        public bool IsWinningStone
        {
            get { return _isWinningStone; }
            private set { SetProperty(ref _isWinningStone, value); }
        }

        public bool IsLastMove
        {
            get { return _isLastMove; }
            private set { SetProperty(ref _isLastMove, value); }
        }

        public string AccessibilityLabel
        {
            get
            {
                string state = Stone == Stone.Black
                    ? "黑棋"
                    : Stone == Stone.White ? "白棋" : "空位";

                return string.Format("第 {0} 行，第 {1} 列，{2}", Row + 1, Column + 1, state);
            }
        }

        public void Update(Stone stone, bool isWinningStone, bool isLastMove)
        {
            Stone = stone;
            IsWinningStone = isWinningStone;
            IsLastMove = isLastMove;
        }

        private static bool IsBoardStarPoint(int row, int column)
        {
            return (row == 3 && column == 3) ||
                   (row == 3 && column == 11) ||
                   (row == 11 && column == 3) ||
                   (row == 11 && column == 11) ||
                   (row == 7 && column == 7);
        }
    }
}
