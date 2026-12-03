using GameTemplateMAUI.ViewModels;

namespace GameTemplateMAUI.Pages;

public partial class GameHistoryPage : ContentPage
{
	public GameHistoryPage(GameHistoryViewModel vm)
	{
		InitializeComponent();

		this.BindingContext = vm;
	}
}