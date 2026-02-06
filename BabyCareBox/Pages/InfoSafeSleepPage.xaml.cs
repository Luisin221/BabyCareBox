using BabyCareBox.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;

namespace BabyCareBox.Pages;

public partial class InfoSafeSleepPage : ContentPage
{
    public InfoSafeSleepPage()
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

    private void RefreshAllCardStates()
    {
        SetCardState(CardPosicion, ArrowPosicion, FramePosicion.IsVisible);
        SetCardState(CardLugar, ArrowLugar, FrameLugar.IsVisible);
        SetCardState(CardCunaVacia, ArrowCunaVacia, FrameCunaVacia.IsVisible);
        SetCardState(CardDormirJuntos, ArrowDormirJuntos, FrameDormirJuntos.IsVisible);
        SetCardState(CardTemperatura, ArrowTemperatura, FrameTemperatura.IsVisible);
        SetCardState(CardAmbiente, ArrowAmbiente, FrameAmbiente.IsVisible);
    }

    private void ToggleItem(Frame targetFrame, Frame targetCard, Label targetArrow)
    {
        if (targetFrame is null)
            return;

        targetFrame.IsVisible = !targetFrame.IsVisible;
        SetCardState(targetCard, targetArrow, targetFrame.IsVisible);
    }

    private void OnPosicionTapped(object sender, EventArgs e) => ToggleItem(FramePosicion, CardPosicion, ArrowPosicion);
    private void OnLugarTapped(object sender, EventArgs e) => ToggleItem(FrameLugar, CardLugar, ArrowLugar);
    private void OnCunaVaciaTapped(object sender, EventArgs e) => ToggleItem(FrameCunaVacia, CardCunaVacia, ArrowCunaVacia);
    private void OnDormirJuntosTapped(object sender, EventArgs e) => ToggleItem(FrameDormirJuntos, CardDormirJuntos, ArrowDormirJuntos);
    private void OnTemperaturaTapped(object sender, EventArgs e) => ToggleItem(FrameTemperatura, CardTemperatura, ArrowTemperatura);
    private void OnAmbienteTapped(object sender, EventArgs e) => ToggleItem(FrameAmbiente, CardAmbiente, ArrowAmbiente);
}
