using SQLite;
using System.Text.Json;
using TwoKnightsGame;


namespace GameTemplateMAUI.Models
{
    public class GameRecord
    {
        public GameRecord()
        {
        }

        public GameRecord(bool whitewon, List<Move[]> moveHistory,List<GameSnapshot> stateHistory)
        {
            FinishedAt = DateTime.Now;
            MoveHistory = moveHistory;
            WhiteWon = whitewon;
            StateHistory = stateHistory;
        }

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public DateTime FinishedAt { get; set; }
        public bool WhiteWon {  get; set; }

        // This property is NOT stored directly in SQLite.
        [Ignore]
        public List<Move[]> MoveHistory { get; set; } = new();
        [Ignore]
        public List<GameSnapshot> StateHistory { get; set; } = new();

        // This property IS stored in SQLite.
        public string MoveHistoryJson { get; set; } = "[]";
        public string StateHistoryJson { get; set; } = "[]";

        public void PrepareForSaving()
        {
            MoveHistoryJson = JsonSerializer.Serialize(MoveHistory);
            StateHistoryJson = JsonSerializer.Serialize(StateHistory);
        }

        public void RestoreMoveHistory()
        {
            MoveHistory = JsonSerializer.Deserialize<List<Move[]>>(MoveHistoryJson)
                          ?? new List<Move[]>();
            StateHistory = JsonSerializer.Deserialize<List<GameSnapshot>>(StateHistoryJson) ?? new List<GameSnapshot>();
        }
    }
}