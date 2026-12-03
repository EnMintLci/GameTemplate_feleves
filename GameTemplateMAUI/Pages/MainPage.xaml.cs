using GameTemplateMAUI.ViewModels;
using System.Text.Json;
using TwoKnightsGame;
using TwoKnightsGame.Figures;

namespace GameTemplateMAUI
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        private MainPageViewModel vm;

        public MainPage(MainPageViewModel vm)
        {
            InitializeComponent();

            this.vm = vm;
            this.BindingContext = vm;
        }


       
    }
}
