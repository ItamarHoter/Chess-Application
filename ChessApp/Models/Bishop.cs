using System.Collections.Generic;

namespace ChessApp.Models
{
    public class Bishop : Piece
    {
        private static readonly int[,] Directions = { { -1, -1 }, { -1, 1 }, { 1, -1 }, { 1, 1 } };

        public override int MaterialValue => 330;

        public Bishop(PieceColor color) : base(color, PieceType.Bishop) { }

        public override List<Move> GetPseudoLegalMoves(Board board, int row, int col)
        {
            var moves = new List<Move>();
            AddSlidingMoves(board, row, col, Directions, moves);
            return moves;
        }
    }
}
