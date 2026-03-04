using System;

namespace UAppToolKit
{
    public static class TimeExtensions
    {
        public static string GetFormattedTimerText(this TimeSpan time, bool showSeconds = true)
        {
            if(time.TotalDays > 1)
                return $"{time.Days}d {time.Hours}h";

            if (time.Hours != 0)
                return $"{time.Hours}h {time.Minutes}m";

            if (showSeconds)
                return $"{time.Minutes}m {time.Seconds}s";

            return $"{time.Minutes}m";
        }
    }
}