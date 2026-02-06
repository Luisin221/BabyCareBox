using System;
using System.IO;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using BabyCareBox.Services;

namespace BabyCareBox.Pages
{
    public partial class BabyProfilePage : ContentPage
    {
        public BabyProfilePage()
        {
            InitializeComponent();
            LoadSavedData();
            LoadSavedPhoto();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            ProgressTracker.MarkVisited("baby_profile");
        }

        private void LoadSavedData()
        {
            var birth = BabyProfileStore.GetBirthDate();
            if (birth.HasValue)
                BirthDatePicker.Date = birth.Value;

            var weight = BabyProfileStore.GetWeight();
            if (weight.HasValue)
            {
                WeightEntry.Text = weight.Value.Weight.ToString();
                WeightUnitPicker.SelectedItem = weight.Value.Unit;
            }

            NameEntry.Text = BabyProfileStore.GetBabyName();

            UpdateVaccinationButtons(
                BabyProfileStore.GetVaccinationStatus()
            );
        }

        private void OnBirthDateSelected(object sender, DateChangedEventArgs e)
        {
            BabyProfileStore.SaveBirthDate(e.NewDate);
        }

        private void OnWeightChanged(object sender, TextChangedEventArgs e)
        {
            SaveWeightIfValid();
        }

        private void OnWeightUnitChanged(object sender, EventArgs e)
        {
            SaveWeightIfValid();
        }

        private void SaveWeightIfValid()
        {
            if (double.TryParse(WeightEntry.Text, out var w) &&
                WeightUnitPicker.SelectedItem != null)
            {
                BabyProfileStore.SaveWeight(w, WeightUnitPicker.SelectedItem.ToString());
            }
        }

        private void SaveBabyData(object sender, EventArgs e)
        {
            BabyProfileStore.SaveBabyData(
                NameEntry.Text,
                BirthDatePicker.Date
            );

            DisplayAlert("Guardado", "Datos del bebé guardados correctamente", "OK");
        }

        private async void OnPickPhotoClicked(object sender, EventArgs e)
        {
            var photo = await MediaPicker.PickPhotoAsync();
            if (photo == null) return;

            var path = Path.Combine(FileSystem.AppDataDirectory, "baby_photo.jpg");

            using var src = await photo.OpenReadAsync();
            using var dest = File.OpenWrite(path);
            await src.CopyToAsync(dest);

            BabyProfileStore.SaveBabyPhotoPath(path);
            ShowPhoto(path);
        }

        private void LoadSavedPhoto()
        {
            var path = BabyProfileStore.GetBabyPhotoPath();
            if (File.Exists(path))
                ShowPhoto(path);
        }

        private void ShowPhoto(string path)
        {
            BabyPhotoImage.Source = ImageSource.FromFile(path);
            BabyPhotoImage.IsVisible = true;
            PhotoPlaceholder.IsVisible = false;
        }

        private void OnVaccinatedYesClicked(object sender, EventArgs e)
        {
            BabyProfileStore.SaveVaccinationStatus(true);
            UpdateVaccinationButtons(true);
        }

        private void OnVaccinatedNoClicked(object sender, EventArgs e)
        {
            BabyProfileStore.SaveVaccinationStatus(false);
            UpdateVaccinationButtons(false);
        }

        private void UpdateVaccinationButtons(bool vaccinated)
        {
            VaccinatedYesButton.BackgroundColor = vaccinated ? Colors.Green : Colors.Gray;
            VaccinatedNoButton.BackgroundColor = vaccinated ? Colors.Gray : Colors.Red;
        }
    }
}
