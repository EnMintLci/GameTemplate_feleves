using SQLite;
using System.Text.Json;

namespace TwoKnightsGame
{
    public class GameRecord
    {
        public GameRecord()
        {
        }

        public GameRecord(DateTime finishedAt, List<Move[]> moveHistory)
        {
            FinishedAt = finishedAt;
            MoveHistory = moveHistory;
        }

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public DateTime FinishedAt { get; set; }

        // This property is NOT stored directly in SQLite.
        [Ignore]
        public List<Move[]> MoveHistory { get; set; } = new();

        // This property IS stored in SQLite.
        public string MoveHistoryJson { get; set; } = "[]";

        public void PrepareForSaving()
        {
            MoveHistoryJson = JsonSerializer.Serialize(MoveHistory);
        }

        public void RestoreMoveHistory()
        {
            var json = MoveHistoryJson;
            MoveHistory = JsonSerializer.Deserialize<List<Move[]>>(MoveHistoryJson)
                          ?? new List<Move[]>();
        }
    }
}