namespace ChessApp.Models
{
    /// <summary>
    /// Represents a single chess move and stores previous state for Undo and AI search.
    /// </summary>
    public class Move
    {
        public int FromRow { get; }
        public int FromCol { get; }
        public int ToRow { get; }
        public int ToCol { get; }

        public Piece MovedPiece { get; }
        public Piece CapturedPiece { get; set; }
        public bool WasFirstMove { get; set; }

        // Special move flags
        public bool IsCastle { get; set; }
        public bool IsEnPassant { get; set; }
        public int EnPassantCapturedRow { get; set; }
        public int EnPassantCapturedCol { get; set; }
        public PieceType? PromotionType { get; set; }

        // Restores board's previous en passant target square on Undo
        public int PrevEnPassantRow { get; set; } = -1;
        public int PrevEnPassantCol { get; set; } = -1;

        public Move(int fromRow, int fromCol, int toRow, int toCol, Piece movedPiece)
        {
            FromRow = fromRow;
            FromCol = fromCol;
            ToRow = toRow;
            ToCol = toCol;
            MovedPiece = movedPiece;
            WasFirstMove = !movedPiece.HasMoved;
        }
    }
}
