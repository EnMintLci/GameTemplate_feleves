using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwoKnightsGame;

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

    }
}
