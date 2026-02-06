using BabyCareBox.Services;

namespace BabyCareBox.Pages;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ProgressTracker.MarkVisited("home");
    }

    private async void OnExplorarClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("menu");

    private async void OnTipClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("tip");

    private async void OnBabyClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("baby");

    private async void OnKitClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("kit");
}
