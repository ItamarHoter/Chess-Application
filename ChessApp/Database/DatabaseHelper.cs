using System;
using System.Collections.Generic;
using System.IO;
using SQLite;

namespace ChessApp.Database
{
    /// <summary>
    /// Manages SQLite read/write operations for match history (Rubric Section 7).
    /// Requires NuGet packages: sqlite-net-pcl and SQLitePCLRaw.bundle_green
    /// </summary>
    public class DatabaseHelper
    {
        private readonly SQLiteConnection db;

        public DatabaseHelper()
        {
            SQLitePCL.Batteries_V2.Init();

            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Personal),
                "chess_matches.db3");

            db = new SQLiteConnection(dbPath);
            db.CreateTable<GameRecord>();
        }

        public int SaveGame(GameRecord record)
        {
            return db.Insert(record);
        }

        public List<GameRecord> GetAllGames()
        {
            return db.Table<GameRecord>()
                     .OrderByDescending(g => g.PlayedAt)
                     .ToList();
        }

        public int DeleteGame(int id)
        {
            return db.Delete<GameRecord>(id);
        }
    }
}
