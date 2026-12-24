using Gomoku.AI;
using Gomoku.Models;
using Gomoku.Maui.Rendering;
using Microsoft.Maui.Graphics;

namespace Gomoku.Maui;

public partial class MainPage : ContentPage
{
    private const Stone HumanPlayer = Stone.Black;
    private const Stone ComputerPlayer = Stone.White;

    private readonly GomokuGame _game = new();
    private readonly HeuristicGomokuPlayer _computerPlayer = new();
    private readonly BoardDrawable _boardDrawable;
    private bool _isComputerThinking;

    public MainPage()
    {
        InitializeComponent();

        ModePicker.Items.Add("本地双人");
        ModePicker.Items.Add("人机对战");

        _boardDrawable = new BoardDrawable(_game);
        BoardView.Drawable = _boardDrawable;

        ModePicker.SelectedIndex = 0;
        ModePicker.SelectedIndexChanged += OnModeChanged;
        SizeChanged += OnPageSizeChanged;

        UpdateBoardSize(Width);
        RenderAndSynchronize();
    }

    private bool IsComputerMode
    {
        get { return ModePicker.SelectedIndex == 1; }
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

    private void OnPageSizeChanged(object sender, EventArgs e)
    {
        UpdateBoardSize(Width);
    }

    private void UpdateBoardSize(double pageWidth)
    {
        if (pageWidth <= 0)
        {
            return;
        }

        // Match the 16 DIP page padding on both sides, but avoid making the
        // board excessively large on tablets. Small phones can scroll.
        double boardSize = Math.Clamp(pageWidth - 32, 240, 600);
        if (Math.Abs(BoardCard.WidthRequest - boardSize) > 0.5)
        {
            BoardCard.WidthRequest = boardSize;
            BoardCard.HeightRequest = boardSize;
            BoardView.Invalidate();
        }
    }

    private void OnModeChanged(object sender, EventArgs e)
    {
        if (ModePicker.SelectedIndex < 0 || _isComputerThinking)
        {
            return;
        }

        RestartGame();
    }

    private void OnRestartClicked(object sender, EventArgs e)
    {
        RestartGame();
    }

    private void RestartGame()
    {
        if (_isComputerThinking)
        {
            return;
        }

        _game.Restart();
        RenderAndSynchronize();
    }

    private void OnUndoClicked(object sender, EventArgs e)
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

        RenderAndSynchronize();
    }

    private async void OnBoardTapped(object sender, TappedEventArgs e)
    {
        if (!CanHumanPlay)
        {
            return;
        }

        Point? position = e.GetPosition(BoardView);
        if (!position.HasValue || BoardView.Width <= 0 || BoardView.Height <= 0)
        {
            return;
        }

        var dirtyRect = new RectF(
            0,
            0,
            (float)BoardView.Width,
            (float)BoardView.Height);
        var touchPoint = new PointF((float)position.Value.X, (float)position.Value.Y);

        if (!BoardGeometry.TryGetCell(dirtyRect, touchPoint, out int row, out int column) ||
            !_game.TryPlaceStone(row, column))
        {
            return;
        }

        RenderAndSynchronize();

        if (!IsComputerMode ||
            _game.Status != GameStatus.Playing ||
            _game.CurrentPlayer != ComputerPlayer)
        {
            return;
        }

        _isComputerThinking = true;
        SynchronizeState();

        try
        {
            BoardPosition computerMove = await Task.Run(
                () => _computerPlayer.ChooseMove(_game, ComputerPlayer));

            if (_game.Status == GameStatus.Playing &&
                _game.CurrentPlayer == ComputerPlayer)
            {
                _game.TryPlaceStone(computerMove.Row, computerMove.Column);
            }
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "提示",
                "电脑计算时出现错误，请悔棋或重新开始。",
                "确定");
        }
        finally
        {
            _isComputerThinking = false;
            RenderAndSynchronize();
        }
    }

    private void RenderAndSynchronize()
    {
        BoardView.Invalidate();
        SynchronizeState();
    }

    private void SynchronizeState()
    {
        switch (_game.Status)
        {
            case GameStatus.BlackWon:
                StatusLabel.Text = IsComputerMode ? "你赢了！" : "黑棋获胜！";
                break;
            case GameStatus.WhiteWon:
                StatusLabel.Text = IsComputerMode ? "电脑获胜！" : "白棋获胜！";
                break;
            case GameStatus.Draw:
                StatusLabel.Text = "和棋";
                break;
            default:
                if (IsComputerMode)
                {
                    StatusLabel.Text = _isComputerThinking ||
                                        _game.CurrentPlayer == ComputerPlayer
                        ? "电脑思考中…"
                        : "轮到你了（黑棋）";
                }
                else
                {
                    StatusLabel.Text = _game.CurrentPlayer == Stone.Black
                        ? "黑棋回合"
                        : "白棋回合";
                }

                break;
        }

        MoveCountLabel.Text = string.Format("{0} 手", _game.MoveCount);
        LastMoveLabel.Text = FormatLastMove(_game.LastMove);

        ModePicker.IsEnabled = !_isComputerThinking;
        RestartButton.IsEnabled = !_isComputerThinking;
        UndoButton.IsEnabled = !_isComputerThinking && _game.MoveCount > 0;
        ThinkingIndicator.IsVisible = _isComputerThinking;
        ThinkingIndicator.IsRunning = _isComputerThinking;

        SemanticProperties.SetDescription(
            BoardView,
            string.Format(
                "五子棋棋盘。{0}，总手数 {1}，最后一手 {2}",
                StatusLabel.Text,
                _game.MoveCount,
                LastMoveLabel.Text));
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
