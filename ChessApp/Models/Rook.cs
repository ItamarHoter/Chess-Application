using System.Collections.Generic;

namespace ChessApp.Models
{
    public class Rook : Piece
    {
        private static readonly int[,] Directions = { { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 } };

        public override int MaterialValue => 500;

        public Rook(PieceColor color) : base(color, PieceType.Rook) { }

        public override List<Move> GetPseudoLegalMoves(Board board, int row, int col)
        {
            var moves = new List<Move>();
            AddSlidingMoves(board, row, col, Directions, moves);
            return moves;
        }
    }
}
