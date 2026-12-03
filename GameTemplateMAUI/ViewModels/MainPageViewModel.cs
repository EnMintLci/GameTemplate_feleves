using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using GameTemplateMAUI.Models;
using GameTemplateMAUI.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TwoKnightsGame;
using TwoKnightsGame.Figures;

namespace GameTemplateMAUI.ViewModels
{
    public partial class MainPageViewModel:ObservableObject
    {
        [RelayCommand]
        private async Task StartGame()
        {
            await Shell.Current.GoToAsync(nameof(GamePage));
        }
        [RelayCommand]
        private async Task GameHistory()
        {
            await Shell.Current.GoToAsync(nameof(GameHistoryPage));
            
        }

       
    }
}
