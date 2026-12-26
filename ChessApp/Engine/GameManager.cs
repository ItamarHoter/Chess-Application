using System;
using System.Collections.Generic;
using ChessApp.Models;

namespace ChessApp.Engine
{
    public enum GameResult
    {
        Ongoing,
        WhiteWinsCheckmate,
        BlackWinsCheckmate,
        Stalemate,
        TimeoutWhiteLost,
        TimeoutBlackLost
    }

    /// <summary>
    /// Enforces legal chess rules, turn switching, check/checkmate, and game events.
    /// </summary>
    public class GameManager
    {
        public Board Board { get; } = new Board();
        public PieceColor CurrentTurn { get; private set; } = PieceColor.White;
        public GameResult Result { get; private set; } = GameResult.Ongoing;
        public bool IsGameOver => Result != GameResult.Ongoing;

        // C# Events for the UI layer (Rubric 6.8)
        public event Action<PieceColor> OnCheck;
        public event Action<GameResult> OnGameOver;

        public void ResetGame()
        {
            Board.SetupInitialPosition();
            CurrentTurn = PieceColor.White;
            Result = GameResult.Ongoing;
        }

        public List<Move> GetLegalMovesForSquare(int row, int col)
        {
            Piece piece = Board.Grid[row, col];
            if (piece == null || piece.Color != CurrentTurn || IsGameOver)
                return new List<Move>();

            return FilterLegalMoves(piece.GetPseudoLegalMoves(Board, row, col), CurrentTurn);
        }

        public List<Move> GetAllLegalMoves(PieceColor color)
        {
            var legalMoves = new List<Move>();
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Piece piece = Board.Grid[r, c];
                    if (piece != null && piece.Color == color)
                    {
                        legalMoves.AddRange(FilterLegalMoves(piece.GetPseudoLegalMoves(Board, r, c), color));
                    }
                }
            }
            return legalMoves;
        }

        private List<Move> FilterLegalMoves(List<Move> candidates, PieceColor color)
        {
            var legal = new List<Move>();
            PieceColor opponent = color == PieceColor.White ? PieceColor.Black : PieceColor.White;

            foreach (var move in candidates)
            {
                // Castling cannot start in check or pass through an attacked square
                if (move.IsCastle)
                {
                    if (IsInCheck(color)) continue;
                    int midCol = (move.FromCol + move.ToCol) / 2;
                    if (IsSquareAttacked(move.FromRow, midCol, opponent)) continue;
                }

                Board.ExecuteMove(move);
                bool leavesKingInCheck = IsInCheck(color);
                Board.UndoLastMove();

                if (!leavesKingInCheck)
                {
                    legal.Add(move);
                }
            }

            return legal;
        }

        public void ApplyMove(Move move)
        {
            if (IsGameOver) return;

            Board.ExecuteMove(move);
            CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;

            bool inCheck = IsInCheck(CurrentTurn);
            var nextMoves = GetAllLegalMoves(CurrentTurn);

            if (nextMoves.Count == 0)
            {
                Result = inCheck
                    ? (CurrentTurn == PieceColor.White ? GameResult.BlackWinsCheckmate : GameResult.WhiteWinsCheckmate)
                    : GameResult.Stalemate;
                OnGameOver?.Invoke(Result);
            }
            else if (inCheck)
            {
                OnCheck?.Invoke(CurrentTurn);
            }
        }

        public void EndByTimeout(PieceColor loser)
        {
            if (IsGameOver) return;
            Result = loser == PieceColor.White ? GameResult.TimeoutWhiteLost : GameResult.TimeoutBlackLost;
            OnGameOver?.Invoke(Result);
        }

        public bool IsInCheck(PieceColor kingColor)
        {
            int kingRow = -1, kingCol = -1;
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    if (Board.Grid[r, c] is King k && k.Color == kingColor)
                    {
                        kingRow = r;
                        kingCol = c;
                        break;
                    }
                }
                if (kingRow != -1) break;
            }

            if (kingRow == -1) return false;
            PieceColor attacker = kingColor == PieceColor.White ? PieceColor.Black : PieceColor.White;
            return IsSquareAttacked(kingRow, kingCol, attacker);
        }

        public bool IsSquareAttacked(int targetRow, int targetCol, PieceColor byColor)
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Piece p = Board.Grid[r, c];
                    if (p == null || p.Color != byColor) continue;

                    // Avoid infinite castling recursion by checking King adjacency directly
                    if (p is King)
                    {
                        if (Math.Abs(r - targetRow) <= 1 && Math.Abs(c - targetCol) <= 1)
                            return true;
                        continue;
                    }

                    foreach (var move in p.GetPseudoLegalMoves(Board, r, c))
                    {
                        if (move.ToRow == targetRow && move.ToCol == targetCol)
                            return true;
                    }
                }
            }
            return false;
        }
    }
}
