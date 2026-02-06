using BabyCareBox.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;

namespace BabyCareBox.Pages;

public partial class KitProductsPage : ContentPage
{
    public KitProductsPage()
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

    // Refresca el estado visual de TODAS las tarjetas según sus Frames
    private void RefreshAllCardStates()
    {
        SetCardState(CardProducto1, ArrowProducto1, FrameProducto1.IsVisible);
        SetCardState(CardProducto2, ArrowProducto2, FrameProducto2.IsVisible);
        SetCardState(CardProducto3, ArrowProducto3, FrameProducto3.IsVisible);
        SetCardState(CardProducto4, ArrowProducto4, FrameProducto4.IsVisible);
        SetCardState(CardProducto5, ArrowProducto5, FrameProducto5.IsVisible);
        SetCardState(CardProducto6, ArrowProducto6, FrameProducto6.IsVisible);
        SetCardState(CardProducto7, ArrowProducto7, FrameProducto7.IsVisible);
        SetCardState(CardProducto8, ArrowProducto8, FrameProducto8.IsVisible);
        SetCardState(CardProducto9, ArrowProducto9, FrameProducto9.IsVisible);
        SetCardState(CardProducto11, ArrowProducto11, FrameProducto11.IsVisible);
        SetCardState(CardProducto13, ArrowProducto13, FrameProducto13.IsVisible);
        SetCardState(CardProducto15, ArrowProducto15, FrameProducto15.IsVisible);
    }

    // Toggle individual: abre/cierra SOLO el producto tocado
    private void ToggleItem(Frame targetFrame, Frame targetCard, Label targetArrow)
    {
        if (targetFrame is null)
            return;

        targetFrame.IsVisible = !targetFrame.IsVisible;
        SetCardState(targetCard, targetArrow, targetFrame.IsVisible);
    }

    private void OnProducto1Tapped(object sender, EventArgs e) => ToggleItem(FrameProducto1, CardProducto1, ArrowProducto1);
    private void OnProducto2Tapped(object sender, EventArgs e) => ToggleItem(FrameProducto2, CardProducto2, ArrowProducto2);
    private void OnProducto3Tapped(object sender, EventArgs e) => ToggleItem(FrameProducto3, CardProducto3, ArrowProducto3);
    private void OnProducto4Tapped(object sender, EventArgs e) => ToggleItem(FrameProducto4, CardProducto4, ArrowProducto4);
    private void OnProducto5Tapped(object sender, EventArgs e) => ToggleItem(FrameProducto5, CardProducto5, ArrowProducto5);
    private void OnProducto6Tapped(object sender, EventArgs e) => ToggleItem(FrameProducto6, CardProducto6, ArrowProducto6);
    private void OnProducto7Tapped(object sender, EventArgs e) => ToggleItem(FrameProducto7, CardProducto7, ArrowProducto7);
    private void OnProducto8Tapped(object sender, EventArgs e) => ToggleItem(FrameProducto8, CardProducto8, ArrowProducto8);
    private void OnProducto9Tapped(object sender, EventArgs e) => ToggleItem(FrameProducto9, CardProducto9, ArrowProducto9);
    private void OnProducto11Tapped(object sender, EventArgs e) => ToggleItem(FrameProducto11, CardProducto11, ArrowProducto11);
    private void OnProducto13Tapped(object sender, EventArgs e) => ToggleItem(FrameProducto13, CardProducto13, ArrowProducto13);
    private void OnProducto15Tapped(object sender, EventArgs e) => ToggleItem(FrameProducto15, CardProducto15, ArrowProducto15);
}
