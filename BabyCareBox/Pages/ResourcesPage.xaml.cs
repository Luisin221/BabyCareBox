using System;
using System.Windows.Input;
using BabyCareBox.Services;

namespace BabyCareBox.Pages
{
    public partial class ResourcesPage : ContentPage
    {
        public ICommand OpenWebCommand { get; }

        public ResourcesPage()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                // Si hay error en XAML/recursos, no cierres la app: muestra el error
                Content = new ScrollView
                {
                    Content = new VerticalStackLayout
                    {
                        Padding = 24,
                        Spacing = 12,
                        Children =
                        {
                            new Label
                            {
                                Text = "ERROR AL ABRIR RECURSOS",
                                FontSize = 18,
                                FontAttributes = FontAttributes.Bold,
                                TextColor = Colors.Red
                            },
                            new Label
                            {
                                Text = ex.ToString(),
                                FontSize = 12,
                                TextColor = Colors.Black
                            }
                        }
                    }
                };

                return;
            }

            OpenWebCommand = new Command(async () =>
            {
                await Launcher.OpenAsync("https://babycarebox.weebly.com/");
            });

            BindingContext = this;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                ProgressTracker.MarkVisited("resources");

                int visited = ProgressTracker.VisitedCount();
                int total = ProgressTracker.TotalCount();
                int percent = ProgressTracker.ProgressPercent();

                ProgressLabel.Text = $"Progreso: {percent}% ({visited} de {total} secciones)";

                bool completed = ProgressTracker.IsCompleted();

                DiplomaButton.IsEnabled = completed;
                DiplomaButton.Text = completed ? "VER DIPLOMA" : "DIPLOMA BLOQUEADO";
                DiplomaButton.Opacity = completed ? 1 : 0.6;
            }
            catch (Exception ex)
            {
                // No mates la app por un error inesperado
                System.Diagnostics.Debug.WriteLine("ResourcesPage OnAppearing error: " + ex);

                if (ProgressLabel != null)
                    ProgressLabel.Text = "Progreso: no disponible";

                if (DiplomaButton != null)
                {
                    DiplomaButton.IsEnabled = false;
                    DiplomaButton.Text = "DIPLOMA BLOQUEADO";
                    DiplomaButton.Opacity = 0.6;
                }
            }
        }

        private async void OnDiplomaClicked(object sender, EventArgs e)
        {
            if (!ProgressTracker.IsCompleted())
            {
                await DisplayAlert(
                    "Aun no disponible",
                    "Recorre todas las secciones de la aplicacion para desbloquear el diploma.",
                    "OK");
                return;
            }

            await Shell.Current.GoToAsync("diploma");
        }
    }
}