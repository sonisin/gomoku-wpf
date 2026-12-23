using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Gomoku.AI;
using Gomoku.Models;

namespace Gomoku.ViewModels
{
    public sealed class MainViewModel : ViewModelBase
    {
        private const Stone HumanPlayer = Stone.Black;
        private const Stone ComputerPlayer = Stone.White;

        private readonly GomokuGame _game;
        private readonly HeuristicGomokuPlayer _computerPlayer;
        private GameMode _gameMode;
        private bool _isComputerThinking;
        private string _statusText;
        private int _moveCount;
        private string _lastMoveText;
        private bool _canUndo;

        public MainViewModel()
        {
            _game = new GomokuGame();
            _computerPlayer = new HeuristicGomokuPlayer();
            Cells = new ObservableCollection<CellViewModel>();

            GameModes = new List<KeyValuePair<GameMode, string>>
            {
                new KeyValuePair<GameMode, string>(Models.GameMode.TwoPlayers, "本地双人"),
                new KeyValuePair<GameMode, string>(Models.GameMode.HumanVsComputer, "人机对战")
            };

            for (int row = 0; row < GomokuGame.BoardSize; row++)
            {
                for (int column = 0; column < GomokuGame.BoardSize; column++)
                {
                    Cells.Add(new CellViewModel(row, column));
                }
            }

            PlaceStoneCommand = new RelayCommand<CellViewModel>(
                PlaceStone,
                cell => CanHumanPlay && cell.Stone == Stone.Empty);
            RestartCommand = new RelayCommand(Restart, () => CanRestart);
            UndoCommand = new RelayCommand(Undo, () => CanUndo);

            RefreshCells();
            SynchronizeState();
        }

        public ObservableCollection<CellViewModel> Cells { get; }

        public IReadOnlyList<KeyValuePair<GameMode, string>> GameModes { get; }

        public ICommand PlaceStoneCommand { get; }

        public ICommand RestartCommand { get; }

        public ICommand UndoCommand { get; }

        public GameMode SelectedGameMode
        {
            get { return _gameMode; }
            set
            {
                if (_gameMode == value || _isComputerThinking)
                {
                    return;
                }

                _gameMode = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsComputerMode));
                Restart();
            }
        }

        public bool IsComputerMode
        {
            get { return _gameMode == GameMode.HumanVsComputer; }
        }

        public bool IsComputerThinking
        {
            get { return _isComputerThinking; }
        }

        public bool CanRestart
        {
            get { return !_isComputerThinking; }
        }

        public bool CanChangeSettings
        {
            get { return !_isComputerThinking; }
        }

        public Stone CurrentPlayer
        {
            get { return _game.CurrentPlayer; }
        }

        public GameStatus Status
        {
            get { return _game.Status; }
        }

        public bool IsGameOver
        {
            get { return _game.Status != GameStatus.Playing; }
        }

        public string StatusText
        {
            get { return _statusText; }
            private set { SetProperty(ref _statusText, value); }
        }

        public int MoveCount
        {
            get { return _moveCount; }
            private set { SetProperty(ref _moveCount, value); }
        }

        public string LastMoveText
        {
            get { return _lastMoveText; }
            private set { SetProperty(ref _lastMoveText, value); }
        }

        public bool CanUndo
        {
            get { return _canUndo; }
            private set { SetProperty(ref _canUndo, value); }
        }

        private bool CanHumanPlay
        {
            get
            {
                return _game.Status == GameStatus.Playing &&
                       !_isComputerThinking &&
                       (!IsComputerMode || _game.CurrentPlayer == HumanPlayer);
            }
        }

        private async void PlaceStone(CellViewModel cell)
        {
            if (cell == null || !CanHumanPlay || !_game.TryPlaceStone(cell.Row, cell.Column))
            {
                return;
            }

            RefreshCells();
            SynchronizeState();

            if (!IsComputerMode ||
                _game.Status != GameStatus.Playing ||
                _game.CurrentPlayer != ComputerPlayer)
            {
                return;
            }

            _isComputerThinking = true;
            SynchronizeState();

            BoardPosition computerMove = await Task.Run(
                () => _computerPlayer.ChooseMove(_game, ComputerPlayer));

            if (_game.Status == GameStatus.Playing && _game.CurrentPlayer == ComputerPlayer)
            {
                _game.TryPlaceStone(computerMove.Row, computerMove.Column);
            }

            _isComputerThinking = false;
            RefreshCells();
            SynchronizeState();
        }

        private void Undo()
        {
            if (_isComputerThinking || !_game.TryUndo())
            {
                return;
            }

            // In computer mode, remove the computer's response as well as the
            // player's preceding move whenever a complete round is available.
            if (IsComputerMode &&
                _game.Status == GameStatus.Playing &&
                _game.CurrentPlayer == ComputerPlayer &&
                _game.MoveCount > 0)
            {
                _game.TryUndo();
            }

            RefreshCells();
            SynchronizeState();
        }

        private void Restart()
        {
            _game.Restart();
            RefreshCells();
            SynchronizeState();
        }

        private void RefreshCells()
        {
            var winningPositions = new HashSet<BoardPosition>(_game.WinningLine);
            BoardPosition? lastMove = _game.LastMove;

            foreach (CellViewModel cell in Cells)
            {
                var position = new BoardPosition(cell.Row, cell.Column);
                bool isLastMove = lastMove.HasValue && lastMove.Value == position;

                cell.Update(
                    _game.GetStone(cell.Row, cell.Column),
                    winningPositions.Contains(position),
                    isLastMove);
            }
        }

        private void SynchronizeState()
        {
            OnPropertyChanged(nameof(CurrentPlayer));
            OnPropertyChanged(nameof(Status));
            OnPropertyChanged(nameof(IsGameOver));
            OnPropertyChanged(nameof(IsComputerThinking));
            OnPropertyChanged(nameof(CanRestart));
            OnPropertyChanged(nameof(CanChangeSettings));

            switch (_game.Status)
            {
                case GameStatus.BlackWon:
                    StatusText = IsComputerMode ? "你赢了！" : "黑棋获胜！";
                    break;
                case GameStatus.WhiteWon:
                    StatusText = IsComputerMode ? "电脑获胜！" : "白棋获胜！";
                    break;
                case GameStatus.Draw:
                    StatusText = "和棋";
                    break;
                default:
                    if (IsComputerMode)
                    {
                        StatusText = _isComputerThinking || _game.CurrentPlayer == ComputerPlayer
                            ? "电脑思考中…"
                            : "轮到你了（黑棋）";
                    }
                    else
                    {
                        StatusText = _game.CurrentPlayer == Stone.Black
                            ? "黑棋回合"
                            : "白棋回合";
                    }

                    break;
            }

            MoveCount = _game.MoveCount;
            LastMoveText = FormatLastMove(_game.LastMove);
            CanUndo = _game.MoveCount > 0 && !_isComputerThinking;

            // Re-evaluate all 225 cell commands after the board or game state changes.
            CommandManager.InvalidateRequerySuggested();
        }

        private static string FormatLastMove(BoardPosition? lastMove)
        {
            if (!lastMove.HasValue)
            {
                return "暂无";
            }

            BoardPosition position = lastMove.Value;
            char column = (char)('A' + position.Column);
            return string.Format("{0}{1}", column, position.Row + 1);
        }
    }
}
