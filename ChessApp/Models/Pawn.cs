using System.Collections.Generic;

namespace ChessApp.Models
{
    public class Pawn : Piece
    {
        public override int MaterialValue => 100;

        public Pawn(PieceColor color) : base(color, PieceType.Pawn) { }

        public override List<Move> GetPseudoLegalMoves(Board board, int row, int col)
        {
            var moves = new List<Move>();
            int dir = Color == PieceColor.White ? -1 : 1;
            int startRow = Color == PieceColor.White ? 6 : 1;
            int promoRow = Color == PieceColor.White ? 0 : 7;

            // 1 square forward
            int nextRow = row + dir;
            if (board.IsInside(nextRow, col) && board.Grid[nextRow, col] == null)
            {
                var singleStep = new Move(row, col, nextRow, col, this);
                if (nextRow == promoRow) singleStep.PromotionType = PieceType.Queen;
                moves.Add(singleStep);

                // 2 squares forward from starting rank
                int twoStepRow = row + 2 * dir;
                if (row == startRow && board.IsInside(twoStepRow, col) && board.Grid[twoStepRow, col] == null)
                {
                    moves.Add(new Move(row, col, twoStepRow, col, this));
                }
            }

            // Diagonal captures & En Passant
            int[] diagCols = { col - 1, col + 1 };
            foreach (int targetCol in diagCols)
            {
                if (!board.IsInside(nextRow, targetCol)) continue;

                Piece target = board.Grid[nextRow, targetCol];
                if (target != null && target.Color != Color)
                {
                    var capture = new Move(row, col, nextRow, targetCol, this);
                    if (nextRow == promoRow) capture.PromotionType = PieceType.Queen;
                    moves.Add(capture);
                }
                else if (nextRow == board.EnPassantRow && targetCol == board.EnPassantCol)
                {
                    var ep = new Move(row, col, nextRow, targetCol, this)
                    {
                        IsEnPassant = true,
                        EnPassantCapturedRow = row,
                        EnPassantCapturedCol = targetCol
                    };
                    moves.Add(ep);
                }
            }

            return moves;
        }
    }
}
