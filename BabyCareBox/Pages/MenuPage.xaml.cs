using BabyCareBox.Data;
using BabyCareBox.Models;
using BabyCareBox.Services;

namespace BabyCareBox.Pages;

public partial class MenuPage : ContentPage
{
    private readonly AppDatabase _db;

    public MenuPage(AppDatabase db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ProgressTracker.MarkVisited("info_breastfeeding");
    }

    private async Task SafeGo(string route)
    {
        try
        {
            await Shell.Current.GoToAsync(route);
        }
        catch (Exception ex)
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await Shell.Current.DisplayAlert(
                    "Error de navegación",
                    $"{ex.Message}\n\nRuta: {route}",
                    "OK"
                );
            });
        }
    }

    // ===== Navegación (ya los tenías) =====
    private async void OnBreastfeedingClicked(object sender, EventArgs e)
        => await SafeGo("info/breastfeeding");

    private async void OnCordClicked(object sender, EventArgs e)
        => await SafeGo("info/cord");

    private async void OnSleepClicked(object sender, EventArgs e)
        => await SafeGo("info/sleep");

    private async void OnVaccinesClicked(object sender, EventArgs e)
        => await SafeGo("info/vaccines");

    private async void OnFirstAidClicked(object sender, EventArgs e)
        => await SafeGo("info/firstaid");

    private async void OnEmotionalClicked(object sender, EventArgs e)
        => await SafeGo("info/emotional");

    // ===== Wrappers para TapGesture (nuevo diseño) =====
    private void OnBreastfeedingTapped(object sender, EventArgs e) => OnBreastfeedingClicked(sender, e);
    private void OnCordTapped(object sender, EventArgs e) => OnCordClicked(sender, e);
    private void OnSleepTapped(object sender, EventArgs e) => OnSleepClicked(sender, e);
    private void OnVaccinesTapped(object sender, EventArgs e) => OnVaccinesClicked(sender, e);
    private void OnFirstAidTapped(object sender, EventArgs e) => OnFirstAidClicked(sender, e);
    private void OnEmotionalTapped(object sender, EventArgs e) => OnEmotionalClicked(sender, e);
}

