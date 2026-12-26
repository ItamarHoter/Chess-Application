using System.Collections.Generic;

namespace ChessApp.Models
{
    public class Knight : Piece
    {
        private static readonly int[,] Offsets =
        {
            { -2, -1 }, { -2, 1 }, { -1, -2 }, { -1, 2 },
            {  1, -2 }, {  1, 2 }, {  2, -1 }, {  2, 1 }
        };

        public override int MaterialValue => 320;

        public Knight(PieceColor color) : base(color, PieceType.Knight) { }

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
            return moves;
        }
    }
}
