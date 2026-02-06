using BabyCareBox.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;

namespace BabyCareBox.Pages;

public partial class InfoVaccinesPage : ContentPage
{
    public InfoVaccinesPage()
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

    private void ToggleItem(Frame targetFrame, Frame targetCard, Label targetArrow)
    {
        if (targetFrame is null)
            return;

        targetFrame.IsVisible = !targetFrame.IsVisible;
        SetCardState(targetCard, targetArrow, targetFrame.IsVisible);
    }

    private void RefreshAllCardStates()
    {
        // Intro / recomendaciones / consulta
        SetCardState(CardIntro, ArrowIntro, FrameIntro.IsVisible);
        SetCardState(CardRecom, ArrowRecom, FrameRecom.IsVisible);
        SetCardState(CardConsulta, ArrowConsulta, FrameConsulta.IsVisible);

        // Esquema general (contenedor)
        SetCardState(CardSchedule, ArrowSchedule, FrameSchedule.IsVisible);

        // Items por edad

    }

    // ====== INTRO / RECOM / CONSULTA ======
    private void OnIntroTapped(object sender, EventArgs e) => ToggleItem(FrameIntro, CardIntro, ArrowIntro);
    private void OnRecomTapped(object sender, EventArgs e) => ToggleItem(FrameRecom, CardRecom, ArrowRecom);
    private void OnConsultaTapped(object sender, EventArgs e) => ToggleItem(FrameConsulta, CardConsulta, ArrowConsulta);

    // ====== ESQUEMA (CONTENEDOR) ======
    private void OnScheduleTapped(object sender, EventArgs e)
        => ToggleItem(FrameSchedule, CardSchedule, ArrowSchedule);



}
