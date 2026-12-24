using Gomoku.Models;
using Microsoft.Maui.Graphics;

namespace Gomoku.Maui.Rendering;

/// <summary>
/// Keeps drawing and touch hit-testing on the same coordinate calculation.
/// The board is always the largest centered square that fits the view.
/// </summary>
internal static class BoardGeometry
{
    public const int LineCount = GomokuGame.BoardSize;
    private const float EdgeMarginRatio = 0.055f;

    public static RectF GetBoardRect(RectF dirtyRect)
    {
        float side = Math.Min(dirtyRect.Width, dirtyRect.Height);
        float x = dirtyRect.X + ((dirtyRect.Width - side) / 2f);
        float y = dirtyRect.Y + ((dirtyRect.Height - side) / 2f);
        return new RectF(x, y, side, side);
    }

    public static float GetEdgeMargin(RectF boardRect)
    {
        return boardRect.Width * EdgeMarginRatio;
    }

    public static float GetSpacing(RectF boardRect)
    {
        float margin = GetEdgeMargin(boardRect);
        return (boardRect.Width - (2f * margin)) / (LineCount - 1);
    }

    public static PointF GetCellCenter(RectF boardRect, int row, int column)
    {
        float margin = GetEdgeMargin(boardRect);
        float spacing = GetSpacing(boardRect);
        return new PointF(
            boardRect.X + margin + (column * spacing),
            boardRect.Y + margin + (row * spacing));
    }

    public static bool TryGetCell(
        RectF dirtyRect,
        PointF touchPoint,
        out int row,
        out int column)
    {
        RectF boardRect = GetBoardRect(dirtyRect);
        if (boardRect.Width <= 0f)
        {
            row = -1;
            column = -1;
            return false;
        }

        PointF firstCell = GetCellCenter(boardRect, 0, 0);
        float spacing = GetSpacing(boardRect);
        float relativeRow = (touchPoint.Y - firstCell.Y) / spacing;
        float relativeColumn = (touchPoint.X - firstCell.X) / spacing;

        // Accept touches in the cell area surrounding an intersection, but
        // ignore taps too far into the wooden outer margin.
        if (relativeRow < -0.5f || relativeRow > LineCount - 0.5f ||
            relativeColumn < -0.5f || relativeColumn > LineCount - 0.5f)
        {
            row = -1;
            column = -1;
            return false;
        }

        row = (int)Math.Round(relativeRow, MidpointRounding.AwayFromZero);
        column = (int)Math.Round(relativeColumn, MidpointRounding.AwayFromZero);

        return row >= 0 && row < LineCount &&
               column >= 0 && column < LineCount;
    }
}
