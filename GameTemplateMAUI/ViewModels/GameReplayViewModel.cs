using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwoKnightsGame;

namespace GameTemplateMAUI.ViewModels
{
    [QueryProperty(nameof(Game), "Game")]
    public partial class GameReplayViewModel: ObservableObject
    {
        [ObservableProperty]
        private GameRecord game;
        private GameState currentState;
        public GameReplayViewModel()
        {
        }
    }
}
