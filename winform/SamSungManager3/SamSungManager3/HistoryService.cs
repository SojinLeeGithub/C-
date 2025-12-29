using System;
using System.Data.SQLite;

namespace SamSungManager
{
    public static class HistoryService
    {
        public static void AddHistory(string equipmentId, string action, string userId, string memo = "")
        {
            using (var conn = DBManager.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO EquipmentHistory (Date, EquipmentId, Action, UserId, Memo) VALUES (@Date, @EquipmentId, @Action, @UserId, @Memo)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@EquipmentId", equipmentId);
                    cmd.Parameters.AddWithValue("@Action", action);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Memo", memo);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
