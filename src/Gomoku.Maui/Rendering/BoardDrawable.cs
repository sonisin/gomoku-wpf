using Gomoku.Models;
using Microsoft.Maui.Graphics;

namespace Gomoku.Maui.Rendering;

public sealed class BoardDrawable : IDrawable
{
    private static readonly Color WoodColor = Color.FromArgb("#DDB178");
    private static readonly Color WoodBorderColor = Color.FromArgb("#B88951");
    private static readonly Color GridColor = Color.FromArgb("#76502C");
    private static readonly Color StarColor = Color.FromArgb("#65411F");
    private static readonly Color BlackStoneColor = Color.FromArgb("#202020");
    private static readonly Color BlackHighlightColor = Color.FromArgb("#55FFFFFF");
    private static readonly Color WhiteStoneColor = Color.FromArgb("#FFFCF6");
    private static readonly Color WhiteBorderColor = Color.FromArgb("#B9B2A5");
    private static readonly Color MarkerColor = Color.FromArgb("#E53935");
    private static readonly Color WinningRingColor = Color.FromArgb("#D32F2F");

    private readonly GomokuGame _game;

    public BoardDrawable(GomokuGame game)
    {
        _game = game;
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        RectF boardRect = BoardGeometry.GetBoardRect(dirtyRect);
        if (boardRect.Width <= 0f || boardRect.Height <= 0f)
        {
            return;
        }

        float spacing = BoardGeometry.GetSpacing(boardRect);
        float margin = BoardGeometry.GetEdgeMargin(boardRect);
        float firstX = boardRect.X + margin;
        float firstY = boardRect.Y + margin;
        float lastX = firstX + ((BoardGeometry.LineCount - 1) * spacing);
        float lastY = firstY + ((BoardGeometry.LineCount - 1) * spacing);
        float stoneRadius = spacing * 0.42f;

        float cornerRadius = boardRect.Width * 0.025f;
        canvas.FillColor = WoodColor;
        canvas.FillRoundedRectangle(
            boardRect.X,
            boardRect.Y,
            boardRect.Width,
            boardRect.Height,
            cornerRadius);

        canvas.StrokeColor = WoodBorderColor;
        canvas.StrokeSize = Math.Max(1f, boardRect.Width / 600f);
        canvas.DrawRoundedRectangle(
            boardRect.X,
            boardRect.Y,
            boardRect.Width,
            boardRect.Height,
            cornerRadius);

        DrawGrid(canvas, firstX, firstY, lastX, lastY, spacing, boardRect.Width);
        DrawStarPoints(canvas, boardRect, spacing);
        DrawStones(canvas, boardRect, stoneRadius);
        DrawWinningRings(canvas, boardRect, spacing);
        DrawLastMove(canvas, boardRect, spacing);
    }

    private static void DrawGrid(
        ICanvas canvas,
        float firstX,
        float firstY,
        float lastX,
        float lastY,
        float spacing,
        float boardWidth)
    {
        canvas.StrokeColor = GridColor;
        canvas.StrokeSize = Math.Max(1f, boardWidth / 700f);

        for (int index = 0; index < BoardGeometry.LineCount; index++)
        {
            float offset = index * spacing;
            canvas.DrawLine(firstX, firstY + offset, lastX, firstY + offset);
            canvas.DrawLine(firstX + offset, firstY, firstX + offset, lastY);
        }
    }

    private static void DrawStarPoints(ICanvas canvas, RectF boardRect, float spacing)
    {
        canvas.FillColor = StarColor;
        float radius = Math.Max(2.5f, spacing * 0.09f);
        int[] starIndices = { 3, 7, 11 };

        foreach (int row in starIndices)
        {
            foreach (int column in starIndices)
            {
                // The center and the four traditional star points; skip the
                // other four combinations in this 3-by-3 index loop.
                bool isCenter = row == 7 && column == 7;
                bool isCornerStar = row != 7 && column != 7;
                if (!isCenter && !isCornerStar)
                {
                    continue;
                }

                PointF center = BoardGeometry.GetCellCenter(boardRect, row, column);
                canvas.FillCircle(center, radius);
            }
        }
    }

    private void DrawStones(ICanvas canvas, RectF boardRect, float stoneRadius)
    {
        for (int row = 0; row < GomokuGame.BoardSize; row++)
        {
            for (int column = 0; column < GomokuGame.BoardSize; column++)
            {
                Stone stone = _game.GetStone(row, column);
                if (stone == Stone.Empty)
                {
                    continue;
                }

                PointF center = BoardGeometry.GetCellCenter(boardRect, row, column);

                if (stone == Stone.Black)
                {
                    canvas.FillColor = BlackStoneColor;
                    canvas.FillCircle(center, stoneRadius);

                    canvas.FillColor = BlackHighlightColor;
                    canvas.FillCircle(
                        center.X - (stoneRadius * 0.28f),
                        center.Y - (stoneRadius * 0.32f),
                        stoneRadius * 0.18f);
                }
                else
                {
                    canvas.FillColor = WhiteStoneColor;
                    canvas.FillCircle(center, stoneRadius);

                    canvas.StrokeColor = WhiteBorderColor;
                    canvas.StrokeSize = Math.Max(1f, stoneRadius * 0.07f);
                    canvas.DrawCircle(center, stoneRadius);
                }
            }
        }
    }

    private void DrawWinningRings(ICanvas canvas, RectF boardRect, float spacing)
    {
        canvas.StrokeColor = WinningRingColor;
        canvas.StrokeSize = Math.Max(2f, spacing * 0.085f);

        foreach (BoardPosition position in _game.WinningLine)
        {
            PointF center = BoardGeometry.GetCellCenter(boardRect, position.Row, position.Column);
            canvas.DrawCircle(center, spacing * 0.47f);
        }
    }

    private void DrawLastMove(ICanvas canvas, RectF boardRect, float spacing)
    {
        BoardPosition? lastMove = _game.LastMove;
        if (!lastMove.HasValue)
        {
            return;
        }

        PointF center = BoardGeometry.GetCellCenter(
            boardRect,
            lastMove.Value.Row,
            lastMove.Value.Column);

        canvas.FillColor = MarkerColor;
        canvas.FillCircle(center, Math.Max(2.5f, spacing * 0.1f));
    }
}
