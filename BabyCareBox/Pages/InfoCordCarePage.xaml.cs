using BabyCareBox.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;

namespace BabyCareBox.Pages;

public partial class InfoCordCarePage : ContentPage
{
    public InfoCordCarePage()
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
        SetCardState(CardSeccionA, ArrowSeccionA, FrameSeccionA.IsVisible);
        SetCardState(CardSeccionB, ArrowSeccionB, FrameSeccionB.IsVisible);
        SetCardState(CardSeccionC, ArrowSeccionC, FrameSeccionC.IsVisible);
        SetCardState(CardSeccionE, ArrowSeccionE, FrameSeccionE.IsVisible);
        SetCardState(CardSeccionF, ArrowSeccionF, FrameSeccionF.IsVisible);
    }

    private void ToggleItem(Frame targetFrame, Frame targetCard, Label targetArrow)
    {
        if (targetFrame is null)
            return;

        targetFrame.IsVisible = !targetFrame.IsVisible;
        SetCardState(targetCard, targetArrow, targetFrame.IsVisible);
    }

    private void OnSeccionATapped(object sender, EventArgs e) => ToggleItem(FrameSeccionA, CardSeccionA, ArrowSeccionA);
    private void OnSeccionBTapped(object sender, EventArgs e) => ToggleItem(FrameSeccionB, CardSeccionB, ArrowSeccionB);
    private void OnSeccionCTapped(object sender, EventArgs e) => ToggleItem(FrameSeccionC, CardSeccionC, ArrowSeccionC);

    private void OnSeccionETapped(object sender, EventArgs e) => ToggleItem(FrameSeccionE, CardSeccionE, ArrowSeccionE);
    private void OnSeccionFTapped(object sender, EventArgs e) => ToggleItem(FrameSeccionF, CardSeccionF, ArrowSeccionF);
}
