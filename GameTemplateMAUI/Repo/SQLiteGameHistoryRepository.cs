using SQLite;
using TwoKnightsGame;
using GameTemplateMAUI.Models;

namespace GameTemplateMAUI.Repo;

public class SQLiteGameHistoryRepository : IGameHistoryRepository
{
    private readonly SQLiteAsyncConnection database;

    private readonly Task initialization;

    public SQLiteGameHistoryRepository()
    {
        SQLiteOpenFlags flags =
            SQLiteOpenFlags.ReadWrite |
            SQLiteOpenFlags.Create;

        string databasePath =
            Path.Combine(FileSystem.Current.AppDataDirectory, "games.db3");

        database = new SQLiteAsyncConnection(databasePath, flags);

        initialization = database.CreateTableAsync<GameRecord>();
    }

    public async Task<GameRecord> GetGame(int id)
    {
        await initialization;

        GameRecord game = await database.FindAsync<GameRecord>(id);
        
        game.RestoreMoveHistory();

        return game;
    }

    public async Task<List<GameRecord>> GetGames()
    {
        await initialization;
        var games = await database.Table<GameRecord>().ToListAsync();

        if(games != null)
        {
            foreach (var game in games)
            {
                game.RestoreMoveHistory();
            }
        }


        return  games;
    }

    public async Task SaveGameAsync(GameRecord game)
    {
        await initialization;

        game?.PrepareForSaving();

        await database.InsertAsync(game);
    }

    public async Task DeleteGameAsync(GameRecord game)
    {
        await initialization;

        await database.DeleteAsync(game);
    }
}