using System.Collections.Generic;

namespace ChessApp.Models
{
    public class King : Piece
    {
        private static readonly int[,] Offsets =
        {
            { -1, -1 }, { -1, 0 }, { -1, 1 },
            {  0, -1 },            {  0, 1 },
            {  1, -1 }, {  1, 0 }, {  1, 1 }
        };

        public override int MaterialValue => 20000;

        public King(PieceColor color) : base(color, PieceType.King) { }

        public override List<Move> GetPseudoLegalMoves(Board board, int row, int col)
        {
            var moves = new List<Move>();

            for (int i = 0; i < Offsets.GetLength(0); i++)
            {
                int r = row + Offsets[i, 0];
                int c = col + Offsets[i, 1];
                if (!board.IsInside(r, c)) continue;

                Piece target = board.Grid[r, c];
                if (target == null || target.Color != Color)
                {
                    moves.Add(new Move(row, col, r, c, this));
                }
            }

            // Castling candidates (GameManager verifies squares aren't attacked)
            if (!HasMoved && col == 4)
            {
                // Kingside
                Piece kingsideRook = board.Grid[row, 7];
                if (kingsideRook is Rook && !kingsideRook.HasMoved &&
                    board.Grid[row, 5] == null && board.Grid[row, 6] == null)
                {
                    moves.Add(new Move(row, col, row, 6, this) { IsCastle = true });
                }

                // Queenside
                Piece queensideRook = board.Grid[row, 0];
                if (queensideRook is Rook && !queensideRook.HasMoved &&
                    board.Grid[row, 1] == null && board.Grid[row, 2] == null && board.Grid[row, 3] == null)
                {
                    moves.Add(new Move(row, col, row, 2, this) { IsCastle = true });
                }
            }

            return moves;
        }
    }
}
