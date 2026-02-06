using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;

namespace BabyCareBox.Platforms.Android;

[BroadcastReceiver(Enabled = true, Exported = false)]
public class VaccineAlarmReceiver : BroadcastReceiver
{
    const string ChannelId = "vaccines_channel";

    public override void OnReceive(Context context, Intent intent)
    {
        EnsureChannel(context);

        int notifId = intent.GetIntExtra("notifId", 1001);
        string title = intent.GetStringExtra("title") ?? "Recordatorio";
        string text = intent.GetStringExtra("text") ?? "";

        // IMPORTANTE: usa el Resource generado de TU app (evita ambigüedad)
        int smallIconId = global::BabyCareBox.Resource.Drawable.notify_icon;

        var builder = new NotificationCompat.Builder(context, ChannelId)
            .SetSmallIcon(smallIconId)
            .SetContentTitle(title)
            .SetContentText(text)
            .SetStyle(new NotificationCompat.BigTextStyle().BigText(text))
            .SetPriority((int)NotificationPriority.High)
            .SetAutoCancel(true);

        NotificationManagerCompat.From(context).Notify(notifId, builder.Build());
    }

    static void EnsureChannel(Context context)
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.O) return;

        var nm = (NotificationManager?)context.GetSystemService(Context.NotificationService);
        if (nm == null) return;

        var existing = nm.GetNotificationChannel(ChannelId);
        if (existing != null) return;

        var channel = new NotificationChannel(ChannelId, "Vacunas", NotificationImportance.High)
        {
            Description = "Recordatorios de vacunación"
        };

        nm.CreateNotificationChannel(channel);
    }
}
