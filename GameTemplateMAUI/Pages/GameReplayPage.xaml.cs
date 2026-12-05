using GameTemplateMAUI.ViewModels;

namespace GameTemplateMAUI.Pages;

public partial class GameReplayPage : ContentPage
{
	public GameReplayPage(GameReplayViewModel vm)
	{
		InitializeComponent();

		this.BindingContext = vm;
	}
}