using BabyCareBox.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;

namespace BabyCareBox.Pages;

public partial class InfoFirstAidPage : ContentPage
{
    public InfoFirstAidPage()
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
        arrow.Text = isOpen ? "?" : "›";
    }

    private void RefreshAllCardStates()
    {
        SetCardState(CardAtragantamiento, ArrowAtragantamiento, FrameAtragantamiento.IsVisible);
        SetCardState(CardRcp, ArrowRcp, FrameRcp.IsVisible);
        SetCardState(CardVomitos, ArrowVomitos, FrameVomitos.IsVisible);
        SetCardState(CardRespirar, ArrowRespirar, FrameRespirar.IsVisible);
        SetCardState(CardConvulsiones, ArrowConvulsiones, FrameConvulsiones.IsVisible);
        SetCardState(CardDesmayo, ArrowDesmayo, FrameDesmayo.IsVisible);
        SetCardState(CardQuemaduras, ArrowQuemaduras, FrameQuemaduras.IsVisible);
        SetCardState(CardGolpeCabeza, ArrowGolpeCabeza, FrameGolpeCabeza.IsVisible);
        SetCardState(CardSangradoNasal, ArrowSangradoNasal, FrameSangradoNasal.IsVisible);
        SetCardState(CardSignosAlarma, ArrowSignosAlarma, FrameSignosAlarma.IsVisible);
    }

    private void ToggleItem(Frame targetFrame, Frame targetCard, Label targetArrow)
    {
        if (targetFrame is null)
            return;

        targetFrame.IsVisible = !targetFrame.IsVisible;
        SetCardState(targetCard, targetArrow, targetFrame.IsVisible);
    }

    private void OnAtragantamientoTapped(object sender, EventArgs e) => ToggleItem(FrameAtragantamiento, CardAtragantamiento, ArrowAtragantamiento);
    private void OnRcpTapped(object sender, EventArgs e) => ToggleItem(FrameRcp, CardRcp, ArrowRcp);
    private void OnVomitosTapped(object sender, EventArgs e) => ToggleItem(FrameVomitos, CardVomitos, ArrowVomitos);
    private void OnRespirarTapped(object sender, EventArgs e) => ToggleItem(FrameRespirar, CardRespirar, ArrowRespirar);
    private void OnConvulsionesTapped(object sender, EventArgs e) => ToggleItem(FrameConvulsiones, CardConvulsiones, ArrowConvulsiones);
    private void OnDesmayoTapped(object sender, EventArgs e) => ToggleItem(FrameDesmayo, CardDesmayo, ArrowDesmayo);
    private void OnQuemadurasTapped(object sender, EventArgs e) => ToggleItem(FrameQuemaduras, CardQuemaduras, ArrowQuemaduras);
    private void OnGolpeCabezaTapped(object sender, EventArgs e) => ToggleItem(FrameGolpeCabeza, CardGolpeCabeza, ArrowGolpeCabeza);
    private void OnSangradoNasalTapped(object sender, EventArgs e) => ToggleItem(FrameSangradoNasal, CardSangradoNasal, ArrowSangradoNasal);
    private void OnSignosAlarmaTapped(object sender, EventArgs e) => ToggleItem(FrameSignosAlarma, CardSignosAlarma, ArrowSignosAlarma);
}
