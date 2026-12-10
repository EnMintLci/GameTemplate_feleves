using GameTemplateMAUI.ViewModels;

namespace GameTemplateMAUI.Pages;

public partial class GameReplayPage : ContentPage
{
	public GameReplayPage(GameReplayViewModel vm)
	{
		InitializeComponent();

		this.BindingContext = vm;
	}
    private void OnLoaded(object sender, EventArgs e)
    {
        if (BindingContext is GameReplayViewModel vm)
        {
            vm.Initialize();
        }
    }
}