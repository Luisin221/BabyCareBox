using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BabyCareBox.Models;

namespace BabyCareBox.Services;

public class NotificationScheduler
{
#if ANDROID
    public void ScheduleForBaby(DateTime babyBirthDate, List<VaccineEvent> schedule)
    {
        // Implementación real en Android
        Platforms.Android.AndroidNotificationScheduler.Schedule(schedule);
    }
#else
    public void ScheduleForBaby(DateTime babyBirthDate, List<VaccineEvent> schedule)
    {
        // iOS/Windows: por ahora no hacemos nada
    }
#endif
}
