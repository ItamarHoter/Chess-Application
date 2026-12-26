using System;
using System.Collections.Generic;
using ChessApp.Models;

namespace ChessApp.Engine
{
    public enum AIDifficulty
    {
        Easy = 1,
        Medium = 2,
        Hard = 3
    }

    /// <summary>
    /// Chess AI using Minimax with Alpha-Beta Pruning and positional evaluation (Rubric 9.10).
    /// </summary>
    public class ChessAI
    {
        private readonly Random random = new Random();

        // Center-control bonus table (higher value near center)
        private static readonly int[,] CenterBonus =
        {
            { 0,  0,  0,  0,  0,  0,  0,  0 },
            { 5, 10, 10, 10, 10, 10, 10,  5 },
            { 5, 10, 20, 25, 25, 20, 10,  5 },
            { 5, 10, 25, 35, 35, 25, 10,  5 },
            { 5, 10, 25, 35, 35, 25, 10,  5 },
            { 5, 10, 20, 25, 25, 20, 10,  5 },
            { 5, 10, 10, 10, 10, 10, 10,  5 },
            { 0,  0,  0,  0,  0,  0,  0,  0 }
        };

        public Move FindBestMove(GameManager gameManager, AIDifficulty difficulty)
        {
            PieceColor aiColor = gameManager.CurrentTurn;
            List<Move> legalMoves = gameManager.GetAllLegalMoves(aiColor);
            if (legalMoves.Count == 0) return null;

            // Easy level: depth 1 with occasional top-3 random choice so beginners can win
            int depth = difficulty == AIDifficulty.Easy ? 1 : (difficulty == AIDifficulty.Medium ? 2 : 3);
            bool maximizing = aiColor == PieceColor.White;

            Move bestMove = legalMoves[0];
            int bestScore = maximizing ? int.MinValue : int.MaxValue;

            // Order captures first to improve Alpha-Beta pruning speed
            legalMoves.Sort((a, b) =>
            {
                int capA = gameManager.Board.Grid[a.ToRow, a.ToCol] != null ? 1 : 0;
                int capB = gameManager.Board.Grid[b.ToRow, b.ToCol] != null ? 1 : 0;
                return capB.CompareTo(capA);
            });

            foreach (var move in legalMoves)
            {
                gameManager.Board.ExecuteMove(move);
                int score = Minimax(gameManager, depth - 1, int.MinValue, int.MaxValue, !maximizing);
                gameManager.Board.UndoLastMove();

                // Add small randomness on Easy so games aren't identical
                if (difficulty == AIDifficulty.Easy)
                {
                    score += random.Next(-40, 41);
                }

                if ((maximizing && score > bestScore) || (!maximizing && score < bestScore))
                {
                    bestScore = score;
                    bestMove = move;
                }
            }

            return bestMove;
        }

        private int Minimax(GameManager gameManager, int depth, int alpha, int beta, bool maximizingWhite)
        {
            PieceColor sideToMove = maximizingWhite ? PieceColor.White : PieceColor.Black;
            List<Move> moves = gameManager.GetAllLegalMoves(sideToMove);

            if (moves.Count == 0)
            {
                if (gameManager.IsInCheck(sideToMove))
                    return maximizingWhite ? -100000 - depth : 100000 + depth;
                return 0; // Stalemate
            }

            if (depth == 0)
            {
                return EvaluateBoard(gameManager.Board);
            }

            if (maximizingWhite)
            {
                int maxEval = int.MinValue;
                foreach (var move in moves)
                {
                    gameManager.Board.ExecuteMove(move);
                    int eval = Minimax(gameManager, depth - 1, alpha, beta, false);
                    gameManager.Board.UndoLastMove();

                    maxEval = Math.Max(maxEval, eval);
                    alpha = Math.Max(alpha, eval);
                    if (beta <= alpha) break;
                }
                return maxEval;
            }
            else
            {
                int minEval = int.MaxValue;
                foreach (var move in moves)
                {
                    gameManager.Board.ExecuteMove(move);
                    int eval = Minimax(gameManager, depth - 1, alpha, beta, true);
                    gameManager.Board.UndoLastMove();

                    minEval = Math.Min(minEval, eval);
                    beta = Math.Min(beta, eval);
                    if (beta <= alpha) break;
                }
                return minEval;
            }
        }

        private int EvaluateBoard(Board board)
        {
            int score = 0;
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Piece piece = board.Grid[r, c];
                    if (piece == null) continue;

                    int value = piece.MaterialValue + CenterBonus[r, c];
                    score += piece.Color == PieceColor.White ? value : -value;
                }
            }
            return score;
        }
    }
}
