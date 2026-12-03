using TwoKnightsGame;

public interface IGameHistoryRepository
{
    Task<GameRecord?> GetGame(int id);
    Task<List<GameRecord>> GetGames();
    Task SaveGameAsync(GameRecord game);
    Task DeleteGameAsync(GameRecord game);
}
