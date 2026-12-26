using System;
using SQLite;

namespace ChessApp.Database
{
    /// <summary>
    /// SQLite table representing a completed or saved chess match (Rubric Section 7).
    /// </summary>
    [Table("GameRecords")]
    public class GameRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string WhitePlayer { get; set; }
        public string BlackPlayer { get; set; }
        public string Mode { get; set; }          // "Local" or "AI"
        public string Difficulty { get; set; }    // "None", "Easy", "Medium", "Hard"
        public string ResultText { get; set; }    // e.g. "White Wins (Checkmate)"
        public int TotalMoves { get; set; }
        public DateTime PlayedAt { get; set; }
    }
}
