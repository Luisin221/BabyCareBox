using System;
using System.Collections.Generic;
using Android.App;
using Android.Content;
using BabyCareBox.Models;

namespace BabyCareBox.Platforms.Android;

public static class AndroidNotificationScheduler
{
    public static void Schedule(List<VaccineEvent> schedule)
    {
        // OJO: global:: para evitar conflicto con tu namespace ".Android"
        var context = global::Android.App.Application.Context;
        var alarm = (AlarmManager?)context.GetSystemService(global::Android.Content.Context.AlarmService);
        if (alarm == null) return;

        foreach (var v in schedule)
        {
            // Hora amigable 09:00
            var dayOf = v.DueDate.Date.AddHours(9);
            var dayBefore = v.DueDate.Date.AddDays(-1).AddHours(9);

            int baseId = StableId(v.Key);
            int idBefore = baseId + 1;
            int idDayOf = baseId + 2;

            if (dayBefore >= DateTime.Now)
                SetAlarm(context, alarm, idBefore, dayBefore,
                    "Recordatorio de vacunación",
                    $"Mañana corresponde: {v.Title} ({v.AgeLabel}).");

            if (dayOf >= DateTime.Now)
                SetAlarm(context, alarm, idDayOf, dayOf,
                    "Hoy toca vacuna",
                    $"Hoy corresponde: {v.Title} ({v.AgeLabel}).");
        }
    }

    private static void SetAlarm(Context context, AlarmManager alarm, int notifId, DateTime when, string title, string text)
    {
        var intent = new Intent(context, typeof(VaccineAlarmReceiver));
        intent.PutExtra("notifId", notifId);
        intent.PutExtra("title", title);
        intent.PutExtra("text", text);

        var pending = PendingIntent.GetBroadcast(
            context,
            notifId,
            intent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

        long triggerAt = new DateTimeOffset(when).ToUnixTimeMilliseconds();

        alarm.SetAndAllowWhileIdle(AlarmType.RtcWakeup, triggerAt, pending);
    }

    private static int StableId(string key)
    {
        unchecked
        {
            int hash = 23;
            foreach (var c in key)
                hash = hash * 31 + c;
            return Math.Abs(hash);
        }
    }
}
