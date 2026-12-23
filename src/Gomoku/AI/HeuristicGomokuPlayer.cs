using System;
using System.Collections.Generic;
using Gomoku.Models;

namespace Gomoku.AI
{
    /// <summary>
    /// Scores every candidate position for attack and defense.
    /// The AI looks for immediate wins/blocks and values open lines.
    /// </summary>
    public sealed class HeuristicGomokuPlayer
    {
        private const long WinningScore = 10000000L;
        private const int CandidateRange = 2;

        private static readonly int[,] Directions =
        {
            { 0, 1 },
            { 1, 0 },
            { 1, 1 },
            { 1, -1 }
        };

        private readonly Random _random;

        public HeuristicGomokuPlayer(Random random = null)
        {
            _random = random ?? new Random();
        }

        public BoardPosition ChooseMove(GomokuGame game, Stone player)
        {
            if (game == null)
            {
                throw new ArgumentNullException("game");
            }

            if (player != Stone.Black && player != Stone.White)
            {
                throw new ArgumentException("A real player stone is required.", "player");
            }

            if (game.MoveCount == 0)
            {
                return new BoardPosition(GomokuGame.BoardSize / 2, GomokuGame.BoardSize / 2);
            }

            Stone opponent = player == Stone.Black ? Stone.White : Stone.Black;
            List<BoardPosition> candidates = GetCandidatePositions(game);
            var bestMoves = new List<BoardPosition>();
            long bestScore = long.MinValue;

            foreach (BoardPosition position in candidates)
            {
                long attackScore = EvaluatePosition(game, position, player);
                long defenseScore = EvaluatePosition(game, position, opponent);
                long centerScore = 14L -
                    (Math.Abs(position.Row - 7) + Math.Abs(position.Column - 7));

                // Attacking slightly ahead of defending breaks ties in the AI's favor.
                long score = attackScore + (defenseScore * 9L / 10L) + centerScore;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMoves.Clear();
                    bestMoves.Add(position);
                }
                else if (score == bestScore)
                {
                    bestMoves.Add(position);
                }
            }

            if (bestMoves.Count == 0)
            {
                throw new InvalidOperationException("No legal computer move is available.");
            }

            return bestMoves[_random.Next(bestMoves.Count)];
        }

        private static List<BoardPosition> GetCandidatePositions(GomokuGame game)
        {
            var candidates = new HashSet<BoardPosition>();

            for (int row = 0; row < GomokuGame.BoardSize; row++)
            {
                for (int column = 0; column < GomokuGame.BoardSize; column++)
                {
                    if (game.GetStone(row, column) == Stone.Empty)
                    {
                        continue;
                    }

                    for (int rowOffset = -CandidateRange; rowOffset <= CandidateRange; rowOffset++)
                    {
                        for (int columnOffset = -CandidateRange; columnOffset <= CandidateRange; columnOffset++)
                        {
                            int candidateRow = row + rowOffset;
                            int candidateColumn = column + columnOffset;

                            if (game.IsInsideBoard(candidateRow, candidateColumn) &&
                                game.GetStone(candidateRow, candidateColumn) == Stone.Empty)
                            {
                                candidates.Add(new BoardPosition(candidateRow, candidateColumn));
                            }
                        }
                    }
                }
            }

            return new List<BoardPosition>(candidates);
        }

        private static long EvaluatePosition(GomokuGame game, BoardPosition position, Stone player)
        {
            long totalScore = 0;

            for (int directionIndex = 0; directionIndex < Directions.GetLength(0); directionIndex++)
            {
                totalScore += EvaluateDirection(
                    game,
                    position,
                    player,
                    Directions[directionIndex, 0],
                    Directions[directionIndex, 1]);
            }

            return totalScore;
        }

        private static long EvaluateDirection(
            GomokuGame game,
            BoardPosition position,
            Stone player,
            int rowDelta,
            int columnDelta)
        {
            int consecutive = 1;
            int openEnds = 0;

            int row = position.Row + rowDelta;
            int column = position.Column + columnDelta;

            while (game.IsInsideBoard(row, column) && game.GetStone(row, column) == player)
            {
                consecutive++;
                row += rowDelta;
                column += columnDelta;
            }

            if (game.IsInsideBoard(row, column) && game.GetStone(row, column) == Stone.Empty)
            {
                openEnds++;
            }

            row = position.Row - rowDelta;
            column = position.Column - columnDelta;

            while (game.IsInsideBoard(row, column) && game.GetStone(row, column) == player)
            {
                consecutive++;
                row -= rowDelta;
                column -= columnDelta;
            }

            if (game.IsInsideBoard(row, column) && game.GetStone(row, column) == Stone.Empty)
            {
                openEnds++;
            }

            if (consecutive >= 5)
            {
                return WinningScore;
            }

            if (openEnds == 0)
            {
                return 0;
            }

            switch (consecutive)
            {
                case 4:
                    return openEnds == 2 ? 200000L : 20000L;
                case 3:
                    return openEnds == 2 ? 10000L : 1000L;
                case 2:
                    return openEnds == 2 ? 1000L : 100L;
                default:
                    return openEnds == 2 ? 100L : 10L;
            }
        }
    }
}
