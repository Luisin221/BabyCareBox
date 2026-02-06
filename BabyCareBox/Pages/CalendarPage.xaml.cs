using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using BabyCareBox.Services;

namespace BabyCareBox.Pages
{
    public partial class CalendarPage : ContentPage
    {
        private DateTime _currentMonth;
        private DateTime _selectedDate;

        // Lista interna de “eventos de vacuna”
        private readonly List<VaccineItem> _schedule = new();

        // Colores
        private static readonly Color DefaultDayColor = Color.FromArgb("#CDEAC0"); // verde pastel claro
        private static readonly Color NoteDayColor = Color.FromArgb("#7FB77E");    // verde pastel oscuro (nota)
        private static readonly Color VaccineDayColor = Color.FromArgb("#F8C9C9"); // rojo pastel claro (vacuna)
        private static readonly Color BothDayColor = Color.FromArgb("#E8B36A");    // naranja pastel (vacuna + nota)

        // Botones estado vacuna
        private static readonly Color BtnNeutral = Color.FromArgb("#D9D9D9");   // gris
        private static readonly Color BtnYes = Color.FromArgb("#4E9F6B");       // verde claro
        private static readonly Color BtnNo = Color.FromArgb("#C95A5A");        // rojo claro

        public CalendarPage()
        {
            InitializeComponent();
            _currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        }

        protected override void OnAppearing()
        {
            ProgressTracker.MarkVisited("calendar");
            base.OnAppearing();


            var birthDate = BabyProfileStore.GetBirthDate();
            if (!birthDate.HasValue)
            {
                StatusLabel.Text = "Primero registra la fecha de nacimiento.";
                return;
            }

            StatusLabel.Text = "Toca un día para ver vacunas, escribir una nota y registrar vacunación.";

            // Construye cronograma según lo que me diste
            _schedule.Clear();
            _schedule.AddRange(BuildScheduleFromGuideline(birthDate.Value.Date));

            MonthLabel.Text = FormatMonth(_currentMonth);
            _selectedDate = DateTime.Today;

            RenderCalendar();
            LoadDay(_selectedDate);
            ShowNotePanel(_selectedDate);
        }

        private void OnPrevMonthClicked(object sender, EventArgs e)
        {
            _currentMonth = _currentMonth.AddMonths(-1);
            MonthLabel.Text = FormatMonth(_currentMonth);
            RenderCalendar();
        }

        private void OnNextMonthClicked(object sender, EventArgs e)
        {
            _currentMonth = _currentMonth.AddMonths(1);
            MonthLabel.Text = FormatMonth(_currentMonth);
            RenderCalendar();
        }

        private void RenderCalendar()
        {
            CalendarGrid.Children.Clear();

            var first = new DateTime(_currentMonth.Year, _currentMonth.Month, 1);
            int days = DateTime.DaysInMonth(_currentMonth.Year, _currentMonth.Month);
            int offset = ((int)first.DayOfWeek + 6) % 7; // lunes = 0

            int index = 0;

            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 7; col++)
                {
                    int day = index - offset + 1;

                    if (day < 1 || day > days)
                    {
                        CalendarGrid.Add(new BoxView { Opacity = 0 }, col, row);
                    }
                    else
                    {
                        var date = new DateTime(_currentMonth.Year, _currentMonth.Month, day);

                        bool hasNote = Preferences.ContainsKey(GetNoteKey(date));
                        bool hasVaccine = HasVaccineOn(date);

                        var bg = DefaultDayColor;

                        if (hasVaccine && hasNote) bg = BothDayColor;
                        else if (hasVaccine) bg = VaccineDayColor;
                        else if (hasNote) bg = NoteDayColor;

                        var btn = new Button
                        {
                            Text = day.ToString(),
                            FontSize = 14,
                            FontAttributes = FontAttributes.Bold,

                            HeightRequest = 44,
                            WidthRequest = 44,

                            CornerRadius = 16,
                            Padding = 0,

                            TextColor = Colors.Black,
                            BackgroundColor = bg
                        };

                        // Día seleccionado
                        if (date.Date == _selectedDate.Date)
                            btn.BackgroundColor = Colors.White;

                        btn.Clicked += (_, __) =>
                        {
                            _selectedDate = date;

                            RenderCalendar();
                            LoadDay(date);
                            ShowNotePanel(date);
                        };

                        CalendarGrid.Add(btn, col, row);
                    }

                    index++;
                }
            }
        }

        private void LoadDay(DateTime date)
        {
            SelectedDayLabel.Text = $"Vacunas: {date:dd/MM/yyyy}";

            var items = _schedule
                .Where(v => v.DueDate.Date == date.Date)
                .ToList();

            DayEventsView.ItemsSource = items;

            EmptyDayLabel.IsVisible = items.Count == 0;

            // Si hay vacunas este día, mostrar sección “Registro de vacunación”
            VaccinationFrame.IsVisible = items.Count > 0;

            if (items.Count > 0)
            {
                LoadVaccinationStatus(date);
            }
        }

        private void ShowNotePanel(DateTime date)
        {
            NoteFrame.IsVisible = true;
            NoteDateLabel.Text = $"Nota: {date:dd/MM/yyyy}";

            var key = GetNoteKey(date);
            var saved = Preferences.Get(key, string.Empty);

            NoteEditor.Text = saved;
            SaveNoteButton.Text = string.IsNullOrWhiteSpace(saved) ? "GUARDAR NOTA" : "ACTUALIZAR NOTA";
        }

        private void OnSaveNoteClicked(object sender, EventArgs e)
        {
            var text = NoteEditor.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(text))
            {
                DisplayAlert("Error", "La nota está vacía", "OK");
                return;
            }

            // Una nota por día: misma key, se actualiza
            Preferences.Set(GetNoteKey(_selectedDate), text);

            StatusLabel.Text = $"Nota guardada ? ({_selectedDate:dd/MM/yyyy})";
            SaveNoteButton.Text = "ACTUALIZAR NOTA";

            RenderCalendar();
        }

        // ---------- VACUNAS (estado por día) ----------

        private void OnVaccinatedYesClicked(object sender, EventArgs e)
        {
            SaveVaccinationStatus(_selectedDate, "yes");
            ApplyVaccinationButtonState("yes");
            StatusLabel.Text = $"Vacuna marcada como aplicada ? ({_selectedDate:dd/MM/yyyy})";
        }

        private void OnVaccinatedNoClicked(object sender, EventArgs e)
        {
            SaveVaccinationStatus(_selectedDate, "no");
            ApplyVaccinationButtonState("no");
            StatusLabel.Text = $"Vacuna marcada como no aplicada ?? ({_selectedDate:dd/MM/yyyy})";
        }

        private void LoadVaccinationStatus(DateTime date)
        {
            var status = Preferences.Get(GetVaccinationKey(date), "none");
            ApplyVaccinationButtonState(status);
        }

        private void SaveVaccinationStatus(DateTime date, string status)
        {
            Preferences.Set(GetVaccinationKey(date), status);
        }

        private void ApplyVaccinationButtonState(string status)
        {
            // Neutral
            VaccinatedYesButton.BackgroundColor = BtnNeutral;
            VaccinatedNoButton.BackgroundColor = BtnNeutral;

            if (status == "yes")
                VaccinatedYesButton.BackgroundColor = BtnYes;
            else if (status == "no")
                VaccinatedNoButton.BackgroundColor = BtnNo;
        }

        // ---------- Helpers ----------

        private bool HasVaccineOn(DateTime date)
        {
            return _schedule.Any(v => v.DueDate.Date == date.Date);
        }

        private string GetNoteKey(DateTime date) => $"note_{date:yyyy-MM-dd}";
        private string GetVaccinationKey(DateTime date) => $"vax_status_{date:yyyy-MM-dd}";

        private static string FormatMonth(DateTime month)
        {
            var culture = new CultureInfo("es-EC");
            var text = month.ToString("MMMM yyyy", culture);
            return char.ToUpper(text[0]) + text.Substring(1);
        }

        // ---------- Cronograma según tu guía ----------
        // Nota: como no guardamos hora de nacimiento todavía, esto trabaja por FECHA.
        private static List<VaccineItem> BuildScheduleFromGuideline(DateTime birthDate)
        {
            var list = new List<VaccineItem>();

            // 0–24 horas (se marca “mañana” como fecha por 24h desde nacimiento)
            var d24h = birthDate.AddDays(1);
            list.Add(new VaccineItem(d24h, "BCG", "Protege contra tuberculosis grave. Dosis única. No requiere refuerzo."));
            list.Add(new VaccineItem(d24h, "Hepatitis B (HB)", "Dosis al nacer. La siguiente va incluida en la hexavalente a los 2 meses."));

            // 2 meses
            var d2 = birthDate.AddMonths(2);
            list.Add(new VaccineItem(d2, "Rotavirus (1.ª dosis)", "Próxima dosis a los 4 meses."));
            list.Add(new VaccineItem(d2, "Hexavalente (1.ª dosis)", "Difteria, tétanos, tosferina, hepatitis B, polio, Hib. Próxima a los 4 meses."));
            list.Add(new VaccineItem(d2, "Neumococo 13 (1.ª dosis)", "Próxima dosis a los 4 meses."));

            // 4 meses
            var d4 = birthDate.AddMonths(4);
            list.Add(new VaccineItem(d4, "Rotavirus (2.ª dosis)", "Última dosis. No requiere más."));
            list.Add(new VaccineItem(d4, "Hexavalente (2.ª dosis)", "Próxima a los 6 meses."));
            list.Add(new VaccineItem(d4, "Neumococo 13 (2.ª dosis)", "Próxima a los 6 meses."));

            // 6 meses
            var d6 = birthDate.AddMonths(6);
            list.Add(new VaccineItem(d6, "Hexavalente (3.ª dosis)", "Completa esquema primario. Refuerzo a los 18 meses."));
            list.Add(new VaccineItem(d6, "Neumococo 13 (3.ª dosis)", "Completa esquema. No requiere más dosis."));
            list.Add(new VaccineItem(d6, "Polio bOPV (1.ª dosis)", "Refuerzo a los 18 meses y 5 años."));
            list.Add(new VaccineItem(d6, "Influenza estacional (1.ª dosis)", "Segunda dosis 1 mes después."));

            // 7 meses (segunda influenza)
            var d7 = birthDate.AddMonths(7);
            list.Add(new VaccineItem(d7, "Influenza estacional (2.ª dosis)", "Luego, una dosis cada año."));

            // 12 meses
            var d12 = birthDate.AddMonths(12);
            list.Add(new VaccineItem(d12, "SRP (1.ª dosis)", "Sarampión, rubéola y paperas. Refuerzo a los 18 meses."));
            list.Add(new VaccineItem(d12, "Fiebre Amarilla (FA)", "Dosis única. No requiere refuerzo (zonas de riesgo)."));

            // 15 meses
            var d15 = birthDate.AddMonths(15);
            list.Add(new VaccineItem(d15, "Varicela", "Dosis única. No requiere refuerzo."));

            // 18 meses
            var d18 = birthDate.AddMonths(18);
            list.Add(new VaccineItem(d18, "Hexavalente (refuerzo)", "Refuerzo."));
            list.Add(new VaccineItem(d18, "Polio bOPV (2.ª dosis)", "Refuerzo."));
            list.Add(new VaccineItem(d18, "SRP (2.ª dosis)", "Refuerzo. Próxima vacuna a los 5 años."));

            // 5 años
            var d5y = birthDate.AddYears(5);
            list.Add(new VaccineItem(d5y, "DPT (refuerzo)", "Difteria, tosferina y tétanos."));
            list.Add(new VaccineItem(d5y, "Polio bOPV (refuerzo final)", "Completa esquema de polio."));

            return list;
        }

        // Modelo interno simple para mostrar en UI
        private sealed class VaccineItem
        {
            public DateTime DueDate { get; }
            public string Title { get; }
            public string Detail { get; }

            public VaccineItem(DateTime dueDate, string title, string detail)
            {
                DueDate = dueDate;
                Title = title;
                Detail = detail;
            }
        }
    }
}