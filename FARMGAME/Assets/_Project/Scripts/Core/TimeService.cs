using System;

namespace EcoFarm
{
    public static class TimeService
    {
        public const float MinOfflineSeconds = 120f;

        public static long GetUtcUnixSeconds()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        public static float CalculateClampedOfflineSeconds(long lastSaveUnixSeconds, long nowUnixSeconds, float maxOfflineHours = 8.0f)
        {
            if (lastSaveUnixSeconds <= 0 || nowUnixSeconds <= lastSaveUnixSeconds)
                return 0f;

            long delta = nowUnixSeconds - lastSaveUnixSeconds;
            if (delta < MinOfflineSeconds)
                return 0f;

            float maxSeconds = Math.Max(MinOfflineSeconds, maxOfflineHours * 3600f);
            return delta > maxSeconds ? maxSeconds : delta;
        }
    }
}
