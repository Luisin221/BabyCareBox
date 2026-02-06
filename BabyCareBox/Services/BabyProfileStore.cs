using System;
using Microsoft.Maui.Storage;

namespace BabyCareBox.Services
{
    public static class BabyProfileStore
    {
        private const string BirthDateKey = "birthDate";
        private const string WeightKey = "weight";
        private const string UnitKey = "unit";
        private const string DailyNoteKey = "dailyNote";
        private const string VaccinationStatusKey = "vaccinationStatus";
        private const string BabyNameKey = "babyName";
        private const string BabyPhotoPathKey = "babyPhotoPath";

        // FECHA DE NACIMIENTO
        public static void SaveBirthDate(DateTime birthDate)
        {
            Preferences.Set(BirthDateKey, birthDate.ToString("yyyy-MM-dd"));
        }

        public static DateTime? GetBirthDate()
        {
            var value = Preferences.Get(BirthDateKey, string.Empty);
            if (string.IsNullOrEmpty(value)) return null;
            return DateTime.Parse(value);
        }

        // PESO
        public static void SaveWeight(double weight, string unit)
        {
            Preferences.Set(WeightKey, weight.ToString());
            Preferences.Set(UnitKey, unit);
        }

        public static (double Weight, string Unit)? GetWeight()
        {
            var weightStr = Preferences.Get(WeightKey, string.Empty);
            var unit = Preferences.Get(UnitKey, string.Empty);

            if (string.IsNullOrEmpty(weightStr) || string.IsNullOrEmpty(unit))
                return null;

            return (double.Parse(weightStr), unit);
        }

        // NOTA DIARIA
        public static void SaveDailyNote(string note)
        {
            Preferences.Set(DailyNoteKey, note);
        }

        public static string GetDailyNote()
        {
            return Preferences.Get(DailyNoteKey, string.Empty);
        }

        // VACUNA
        public static void SaveVaccinationStatus(bool vaccinated)
        {
            Preferences.Set(VaccinationStatusKey, vaccinated);
        }

        public static bool GetVaccinationStatus()
        {
            return Preferences.Get(VaccinationStatusKey, false);
        }

        // DATOS DEL BEBÉ
        public static void SaveBabyData(string name, DateTime birthDate)
        {
            Preferences.Set(BabyNameKey, name);
            SaveBirthDate(birthDate);
        }

        public static string GetBabyName()
        {
            return Preferences.Get(BabyNameKey, string.Empty);
        }

        // FOTO DEL BEBÉ (CLAVE DE TODO)
        public static void SaveBabyPhotoPath(string path)
        {
            Preferences.Set(BabyPhotoPathKey, path);
        }

        public static string GetBabyPhotoPath()
        {
            return Preferences.Get(BabyPhotoPathKey, string.Empty);
        }
    }
}