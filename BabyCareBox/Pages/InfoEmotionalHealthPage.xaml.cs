using BabyCareBox.Services;

namespace BabyCareBox.Pages;

public partial class InfoEmotionalHealthPage : ContentPage
{
	public InfoEmotionalHealthPage()
	{
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();
        ProgressTracker.MarkVisited("info_breastfeeding");
    }
}