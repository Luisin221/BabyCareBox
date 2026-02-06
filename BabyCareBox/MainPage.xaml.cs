namespace BabyCareBox
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnProbarClicked(object sender, EventArgs e)
        {
            await DisplayAlert(
                "Correcto",
                "La interfaz funciona correctamente",
                "OK"
            );
        }
    }
}

