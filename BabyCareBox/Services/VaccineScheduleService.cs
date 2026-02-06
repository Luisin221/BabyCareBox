using System;
using System.Collections.Generic;
using BabyCareBox.Models;

namespace BabyCareBox.Services
{
    public static class VaccineScheduleService
    {
        public static List<VaccineEvent> BuildSchedule(DateTime birthDate)
        {
            var b = birthDate.Date;

            // Nota: Para "0–24h" usamos el mismo día (puedes ajustar a b.AddHours(2) si quieres)
            var list = new List<VaccineEvent>
            {
                New("bcg_birth", "BCG", "Recién nacido (0–24h)", b),
                New("hb_birth",  "Hepatitis B (HB)", "Recién nacido (0–24h)", b),

                New("rota_2m_1", "Rotavirus (1.ª dosis)", "2 meses", b.AddMonths(2)),
                New("hexa_2m_1", "Hexavalente (1.ª dosis)", "2 meses", b.AddMonths(2)),
                New("pneu_2m_1", "Neumococo 13 (1.ª dosis)", "2 meses", b.AddMonths(2)),

                New("rota_4m_2", "Rotavirus (2.ª dosis)", "4 meses", b.AddMonths(4)),
                New("hexa_4m_2", "Hexavalente (2.ª dosis)", "4 meses", b.AddMonths(4)),
                New("pneu_4m_2", "Neumococo 13 (2.ª dosis)", "4 meses", b.AddMonths(4)),

                New("hexa_6m_3", "Hexavalente (3.ª dosis)", "6 meses", b.AddMonths(6)),
                New("pneu_6m_3", "Neumococo 13 (3.ª dosis)", "6 meses", b.AddMonths(6)),
                New("polio_6m_1","Polio bOPV (1.ª dosis)", "6 meses", b.AddMonths(6)),
                New("flu_6m_1",  "Influenza estacional (1.ª dosis)", "6 meses", b.AddMonths(6)),

                New("flu_7m_2",  "Influenza estacional (2.ª dosis)", "7 meses", b.AddMonths(7)),

                New("srp_12m_1", "SRP (1.ª dosis)", "12 meses", b.AddMonths(12)),
                New("fa_12m_1",  "Fiebre Amarilla (FA)", "12 meses", b.AddMonths(12)),

                New("var_15m_1", "Varicela", "15 meses", b.AddMonths(15)),

                New("hexa_18m_r","Hexavalente (refuerzo)", "18 meses", b.AddMonths(18)),
                New("polio_18m_2","Polio bOPV (2.ª dosis)", "18 meses", b.AddMonths(18)),
                New("srp_18m_2", "SRP (2.ª dosis)", "18 meses", b.AddMonths(18)),

                New("dpt_5y_r",  "DPT (refuerzo)", "5 años", b.AddYears(5)),
                New("polio_5y_r","Polio bOPV (refuerzo final)", "5 años", b.AddYears(5)),
            };

            return list;
        }

        internal static List<VaccineEvent> BuildSchedule(object birthDate)
        {
            throw new NotImplementedException();
        }

        private static VaccineEvent New(string key, string title, string ageLabel, DateTime dueDate)
        {
            return new VaccineEvent
            {
                Key = key,
                Title = title,
                AgeLabel = ageLabel,
                DueDate = dueDate.Date
            };
        }
    }
}
