using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwoKnightsGame;
using GameTemplateMAUI.Pages;
using CommunityToolkit.Mvvm.Messaging;
using System.Text.Json;
using GameTemplateMAUI.Models;

namespace GameTemplateMAUI.ViewModels
{
    public partial class GameHistoryViewModel: ObservableObject
    {
        private readonly IGameHistoryRepository _context;
        [ObservableProperty]
        private ObservableCollection<GameRecord> games = new();

        public GameHistoryViewModel(IGameHistoryRepository context)
        {
            _context = context;
            LoadGames();
        }
        public async void LoadGames()
        {
            games.Clear();
            var gs = await _context.GetGames();
            foreach (GameRecord g in gs)
            {
                games.Add(g);
            }
        }
        [RelayCommand]
        private async Task DeleteGameRecordAsync(GameRecord gameRecord)
        {
            await _context.DeleteGameAsync(gameRecord);
            games.Remove(gameRecord);
        }
        [RelayCommand]
        private async Task GameReplay(GameRecord gameRecord)
        {
            var param = new ShellNavigationQueryParameters
            {
                {"Game", gameRecord}
            };
            await Shell.Current.GoToAsync(
                nameof(GameReplayPage),param);
        }
        [RelayCommand]
        private async Task ShareGameAsync(GameRecord game)
        {
            if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
            {
                string json = JsonSerializer.Serialize(game);
                string path = Path.Combine(FileSystem.Current.AppDataDirectory, "tempgame.json");
                //await Share.Default.RequestAsync(new ShareTextRequest()
                //{
                //    Title = "Game Summary",
                //    Text = string.Concat(game.Id, game.WhiteWon, game.MoveHistory.Count)
                //}); 
                File.WriteAllText(path, json);
                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "Game Summary",
                    File = new ShareFile(path, "application/json")
                });
            }
            else WeakReferenceMessenger.Default.Send("no Internet.");
        }
    }
}
