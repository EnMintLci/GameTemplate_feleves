using GameTemplateMAUI.Pages;

namespace GameTemplateMAUI
    
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(GamePage), typeof(GamePage));

            Routing.RegisterRoute(nameof(GameHistoryPage), typeof(GameHistoryPage));

            Routing.RegisterRoute(nameof(GameReplayPage), typeof(GameReplayPage));
        }
    }
}
