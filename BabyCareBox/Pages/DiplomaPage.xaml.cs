using BabyCareBox.Services;

namespace BabyCareBox.Pages;

public partial class DiplomaPage : ContentPage
{
    public DiplomaPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var date = ProgressTracker.GetDiplomaUnlockedDate();
        if (!string.IsNullOrWhiteSpace(date))
            UnlockedDateLabel.Text = $"Logro desbloqueado: {date}";
        else
            UnlockedDateLabel.Text = "";
    }
}
