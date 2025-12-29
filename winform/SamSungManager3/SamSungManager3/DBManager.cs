using System.Data.SQLite;
using System.IO;
namespace SamSungManager
{
    public static class DBManager
    {
        private static string dbPath = "equipment.db";
        private static string connectionString = $"Data Source={dbPath};Version=3;";

        public static SQLiteConnection GetConnection()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
                CreateTables();
            }
            return new SQLiteConnection(connectionString);
        }

        private static void CreateTables()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                CREATE TABLE IF NOT EXISTS EquipmentHistory (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Date TEXT,
                    EquipmentId TEXT,
                    Action TEXT,
                    UserId TEXT,
                    Memo TEXT
                );
            ";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
