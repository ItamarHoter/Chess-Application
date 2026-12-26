using System.Collections.Generic;

namespace ChessApp.Models
{
    public enum PieceColor
    {
        White,
        Black
    }

    public enum PieceType
    {
        Pawn,
        Rook,
        Knight,
        Bishop,
        Queen,
        King
    }

    /// <summary>
    /// Abstract base class for all chess pieces (OOP inheritance and polymorphism).
    /// </summary>
    public abstract class Piece
    {
        public PieceColor Color { get; }
        public PieceType Type { get; }
        public bool HasMoved { get; set; }
        public abstract int MaterialValue { get; }

        protected Piece(PieceColor color, PieceType type)
        {
            Color = color;
            Type = type;
            HasMoved = false;
        }

        /// <summary>
        /// Returns all candidate moves for this piece without checking King safety.
        /// </summary>
        public abstract List<Move> GetPseudoLegalMoves(Board board, int row, int col);

        /// <summary>
        /// Helper for sliding pieces (Rook, Bishop, Queen).
        /// </summary>
        protected void AddSlidingMoves(Board board, int row, int col, int[,] directions, List<Move> moves)
        {
            for (int d = 0; d < directions.GetLength(0); d++)
            {
                int dr = directions[d, 0];
                int dc = directions[d, 1];
                int r = row + dr;
                int c = col + dc;

                while (board.IsInside(r, c))
                {
                    Piece target = board.Grid[r, c];
                    if (target == null)
                    {
                        moves.Add(new Move(row, col, r, c, this));
                    }
                    else
                    {
                        if (target.Color != Color)
                        {
                            moves.Add(new Move(row, col, r, c, this));
                        }
                        break;
                    }
                    r += dr;
                    c += dc;
                }
            }
        }
    }
}
