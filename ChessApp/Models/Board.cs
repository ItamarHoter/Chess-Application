using System;
using System.Collections.Generic;

namespace ChessApp.Models
{
    /// <summary>
    /// Represents the 8x8 chess board, move stack, and reversible move execution.
    /// </summary>
    public class Board
    {
        public Piece[,] Grid { get; } = new Piece[8, 8];
        public Stack<Move> MoveHistory { get; } = new Stack<Move>();

        public int EnPassantRow { get; private set; } = -1;
        public int EnPassantCol { get; private set; } = -1;

        public Board()
        {
            SetupInitialPosition();
        }

        public bool IsInside(int r, int c) => r >= 0 && r < 8 && c >= 0 && c < 8;

        public void SetupInitialPosition()
        {
            Array.Clear(Grid, 0, Grid.Length);
            MoveHistory.Clear();
            EnPassantRow = -1;
            EnPassantCol = -1;

            SetupBackRank(0, PieceColor.Black);
            SetupBackRank(7, PieceColor.White);

            for (int c = 0; c < 8; c++)
            {
                Grid[1, c] = new Pawn(PieceColor.Black);
                Grid[6, c] = new Pawn(PieceColor.White);
            }
        }

        private void SetupBackRank(int row, PieceColor color)
        {
            Grid[row, 0] = new Rook(color);
            Grid[row, 1] = new Knight(color);
            Grid[row, 2] = new Bishop(color);
            Grid[row, 3] = new Queen(color);
            Grid[row, 4] = new King(color);
            Grid[row, 5] = new Bishop(color);
            Grid[row, 6] = new Knight(color);
            Grid[row, 7] = new Rook(color);
        }

        public void ExecuteMove(Move move)
        {
            move.PrevEnPassantRow = EnPassantRow;
            move.PrevEnPassantCol = EnPassantCol;

            if (move.IsEnPassant)
            {
                move.CapturedPiece = Grid[move.EnPassantCapturedRow, move.EnPassantCapturedCol];
                Grid[move.EnPassantCapturedRow, move.EnPassantCapturedCol] = null;
            }
            else
            {
                move.CapturedPiece = Grid[move.ToRow, move.ToCol];
            }

            Grid[move.FromRow, move.FromCol] = null;

            Piece placedPiece = move.MovedPiece;
            if (move.PromotionType.HasValue)
            {
                placedPiece = CreatePromotedPiece(move.MovedPiece.Color, move.PromotionType.Value);
            }

            Grid[move.ToRow, move.ToCol] = placedPiece;
            placedPiece.HasMoved = true;

            // Handle Rook movement for Castling
            if (move.IsCastle)
            {
                if (move.ToCol == 6)
                {
                    Piece rook = Grid[move.ToRow, 7];
                    Grid[move.ToRow, 5] = rook;
                    Grid[move.ToRow, 7] = null;
                    if (rook != null) rook.HasMoved = true;
                }
                else if (move.ToCol == 2)
                {
                    Piece rook = Grid[move.ToRow, 0];
                    Grid[move.ToRow, 3] = rook;
                    Grid[move.ToRow, 0] = null;
                    if (rook != null) rook.HasMoved = true;
                }
            }

            // Update En Passant target square if a pawn moved 2 squares
            if (move.MovedPiece is Pawn && Math.Abs(move.ToRow - move.FromRow) == 2)
            {
                EnPassantRow = (move.FromRow + move.ToRow) / 2;
                EnPassantCol = move.FromCol;
            }
            else
            {
                EnPassantRow = -1;
                EnPassantCol = -1;
            }

            MoveHistory.Push(move);
        }

        public void UndoLastMove()
        {
            if (MoveHistory.Count == 0) return;

            Move move = MoveHistory.Pop();
            EnPassantRow = move.PrevEnPassantRow;
            EnPassantCol = move.PrevEnPassantCol;

            Grid[move.FromRow, move.FromCol] = move.MovedPiece;
            move.MovedPiece.HasMoved = !move.WasFirstMove;

            if (move.IsEnPassant)
            {
                Grid[move.ToRow, move.ToCol] = null;
                Grid[move.EnPassantCapturedRow, move.EnPassantCapturedCol] = move.CapturedPiece;
            }
            else
            {
                Grid[move.ToRow, move.ToCol] = move.CapturedPiece;
            }

            if (move.IsCastle)
            {
                if (move.ToCol == 6)
                {
                    Piece rook = Grid[move.ToRow, 5];
                    Grid[move.ToRow, 7] = rook;
                    Grid[move.ToRow, 5] = null;
                    if (rook != null) rook.HasMoved = false;
                }
                else if (move.ToCol == 2)
                {
                    Piece rook = Grid[move.ToRow, 3];
                    Grid[move.ToRow, 0] = rook;
                    Grid[move.ToRow, 3] = null;
                    if (rook != null) rook.HasMoved = false;
                }
            }
        }

        private Piece CreatePromotedPiece(PieceColor color, PieceType type)
        {
            switch (type)
            {
                case PieceType.Rook: return new Rook(color);
                case PieceType.Knight: return new Knight(color);
                case PieceType.Bishop: return new Bishop(color);
                default: return new Queen(color);
            }
        }
    }
}
