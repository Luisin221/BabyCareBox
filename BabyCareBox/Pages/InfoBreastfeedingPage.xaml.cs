using BabyCareBox.Services;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;


namespace BabyCareBox.Pages;

public partial class InfoBreastfeedingPage : ContentPage
{
    public InfoBreastfeedingPage()
    {
        InitializeComponent();
        RefreshAllCardStates();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        ProgressTracker.MarkVisited("info_breastfeeding");
    }

    private Color GetColorResource(string key, Color fallback)
    {
        try
        {
            if (Application.Current?.Resources != null &&
                Application.Current.Resources.TryGetValue(key, out var value) &&
                value is Color c)
            {
                return c;
            }
        }
        catch
        {
            // Ignorar y usar fallback
        }

        return fallback;
    }

    private void SetCardState(Frame card, Label arrow, bool isOpen)
    {
        if (card is null || arrow is null)
            return;

        var borderClosed = GetColorResource("Gray300", Colors.LightGray);
        var borderOpen = GetColorResource("PrimaryDark", Colors.DarkGreen);

        card.BorderColor = isOpen ? borderOpen : borderClosed;
        arrow.Text = isOpen ? "▼" : "›";
    }

    private async void OnVideoPosicionamientoTapped(object sender, EventArgs e)
    {
        const string url = "https://youtu.be/vrLrHe70774?si=WH3nM6QXIijHjyWq";

        try
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
                await Launcher.Default.OpenAsync(uri);
        }
        catch
        {
            // Opcional: si quieres avisar al usuario
            // await DisplayAlert("Error", "No se pudo abrir el enlace.", "OK");
        }
    }

    private async void OnVideoAgarreTapped(object sender, EventArgs e)
    {
        const string url = "https://youtu.be/Q1U3NJVa098?si=2M5qx802u0SnTzow";

        try
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
                await Launcher.Default.OpenAsync(uri);
        }
        catch
        {
            // Opcional:
            // await DisplayAlert("Error", "No se pudo abrir el video.", "OK");
        }
    }

    private async void OnVideoAlimentacionTapped(object sender, EventArgs e)
    {
        const string url = "https://youtu.be/U_p-HTQywio?si=CNj-MtI2yrZOb9wh";

        try
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
                await Launcher.Default.OpenAsync(uri);
        }
        catch
        {
            // Opcional:
            // await DisplayAlert("Error", "No se pudo abrir el video.", "OK");
        }
    }

    private void RefreshAllCardStates()
    {
        SetCardState(Card21, Arrow21, Frame21.IsVisible);
        SetCardState(Card221, Arrow221, Frame221.IsVisible);
        SetCardState(Card23, Arrow23, Frame23.IsVisible);
        SetCardState(Card24, Arrow24, Frame24.IsVisible);
        SetCardState(Card241, Arrow241, Frame241.IsVisible);
        SetCardState(Card242, Arrow242, Frame242.IsVisible);
        SetCardState(Card25, Arrow25, Frame25.IsVisible);
    }

    private void ToggleItem(Frame targetFrame, Frame targetCard, Label targetArrow)
    {
        if (targetFrame is null)
            return;

        targetFrame.IsVisible = !targetFrame.IsVisible;
        SetCardState(targetCard, targetArrow, targetFrame.IsVisible);
    }

    private void On21Tapped(object sender, EventArgs e) => ToggleItem(Frame21, Card21, Arrow21);
    private void On221Tapped(object sender, EventArgs e) => ToggleItem(Frame221, Card221, Arrow221);
    private void On23Tapped(object sender, EventArgs e) => ToggleItem(Frame23, Card23, Arrow23);
    private void On24Tapped(object sender, EventArgs e) => ToggleItem(Frame24, Card24, Arrow24);
    private void On241Tapped(object sender, EventArgs e) => ToggleItem(Frame241, Card241, Arrow241);
    private void On242Tapped(object sender, EventArgs e) => ToggleItem(Frame242, Card242, Arrow242);
    private void On25Tapped(object sender, EventArgs e) => ToggleItem(Frame25, Card25, Arrow25);



}
