using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Storage;

namespace BabyCareBox.Services
{
    public static class ProgressTracker
    {
        // ✅ Lista de secciones (páginas) que cuentan para el diploma.
        // Ajusta nombres si tus páginas se llaman distinto.
        public static readonly IReadOnlyList<string> Sections = new List<string>
        {
            "home",
            "baby_profile",
            "tip",
            "calendar",
            "resources",
            "kit_products",
            "menu",
            "info_breastfeeding",
            "info_cordcare",
            "info_emotional_health",
            "info_first_aid",
            "info_safe_sleep",
            "info_vaccines"
        };

        private const string Prefix = "progress_visited_";
        private const string DiplomaUnlockedKey = "diploma_unlocked_date";

        public static void MarkVisited(string sectionKey)
        {
            if (string.IsNullOrWhiteSpace(sectionKey))
                return;

            var key = Prefix + sectionKey.Trim().ToLowerInvariant();
            Preferences.Set(key, true);

            // Si ya completó todo, guardamos fecha de desbloqueo (solo una vez)
            if (IsCompleted() && string.IsNullOrWhiteSpace(Preferences.Get(DiplomaUnlockedKey, "")))
            {
                Preferences.Set(DiplomaUnlockedKey, DateTime.Today.ToString("yyyy-MM-dd"));
            }
        }

        public static bool IsVisited(string sectionKey)
        {
            if (string.IsNullOrWhiteSpace(sectionKey))
                return false;

            var key = Prefix + sectionKey.Trim().ToLowerInvariant();
            return Preferences.Get(key, false);
        }

        public static int VisitedCount()
        {
            return Sections.Count(IsVisited);
        }

        public static int TotalCount()
        {
            return Sections.Count;
        }

        public static int ProgressPercent()
        {
            int total = TotalCount();
            if (total == 0) return 0;

            int visited = VisitedCount();
            double pct = (visited * 100.0) / total;
            return (int)Math.Round(pct, MidpointRounding.AwayFromZero);
        }

        public static bool IsCompleted()
        {
            return VisitedCount() >= TotalCount();
        }

        public static string GetDiplomaUnlockedDate()
        {
            return Preferences.Get(DiplomaUnlockedKey, "");
        }

        public static List<string> MissingSections()
        {
            return Sections.Where(s => !IsVisited(s)).ToList();
        }

        public static void ResetAll() // opcional para pruebas
        {
            foreach (var s in Sections)
                Preferences.Remove(Prefix + s);

            Preferences.Remove(DiplomaUnlockedKey);
        }
    }
}
