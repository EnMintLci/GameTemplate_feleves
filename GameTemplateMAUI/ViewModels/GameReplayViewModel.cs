using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using GameTemplateMAUI.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        private GameSnapshot currentState;
        private int stateindex = 0;
        public ObservableCollection<BoardCellViewModel> Cells { get; set; } = new ObservableCollection<BoardCellViewModel>();
        public GameReplayViewModel()
        {
            
        }
        public void Initialize()
        {
            UpdateBoard(0);
        }
        [RelayCommand]
        private void StepForward()
        {
            if (stateindex + 1 < game.StateHistory.Count)
            {
                stateindex++;
                UpdateBoard(stateindex);
            }
            else
            {
                WeakReferenceMessenger.Default.Send("final state reached");
            }
        }
        [RelayCommand]
        private void StepBack()
        {
            if (stateindex > 0)
            {
                stateindex--;
                UpdateBoard(stateindex);
            }
            else
            {
                WeakReferenceMessenger.Default.Send("final state reached");
            }
        }
        private void UpdateBoard(int statenum)
        {
            Cells.Clear();

            int size = 5;
            GameSnapshot state = Game.StateHistory[statenum];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    string text = "";

                    if (state.KnightAX == x && state.KnightAY == y)
                        text = "A";
                    else if (state.KnightBX == x && state.KnightBY == y)
                        text = "B";
                    else if (state.WinningSpotX == x &&
                             state.WinningSpotY == y)
                        text = "W";

                    Cells.Add(new BoardCellViewModel(
                        x, y, text,
                        state.WinningSpotX == x &&
                        state.WinningSpotY == y
                    ));
                }
            }
        }
    }
}
