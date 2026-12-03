using System;

namespace EcoFarm
{
    public struct OfflineEarningsResult
    {
        public float clampedOfflineSeconds;
        public int itemsStoredInBarn;
        public int overflowItemsConverted;
        public double passiveOverflowCash;
    }

    public static class OfflineEarningsCalculator
    {
        public static OfflineEarningsResult Calculate(
            float rawElapsedSeconds,
            float itemsProducedPerMinute,
            int remainingBarnSpace,
            double unitMarketValue,
            bool hasSmartEcoManagementPerk = false,
            EconomyBalanceSO balance = null)
        {
            var res = new OfflineEarningsResult();
            if (rawElapsedSeconds < TimeService.MinOfflineSeconds || itemsProducedPerMinute <= 0f)
                return res;

            float maxHours = balance != null ? balance.maxOfflineHours : 8.0f;
            float maxSeconds = Math.Max(TimeService.MinOfflineSeconds, maxHours * 3600f);
            float clamped = rawElapsedSeconds > maxSeconds ? maxSeconds : rawElapsedSeconds;
            res.clampedOfflineSeconds = clamped;

            int totalProduced = (int)Math.Floor((clamped / 60.0) * itemsProducedPerMinute);
            if (totalProduced <= 0)
                return res;

            int freeSpace = Math.Max(0, remainingBarnSpace);
            int toBarn = Math.Min(totalProduced, freeSpace);
            int overflow = Math.Max(0, totalProduced - toBarn);

            float overflowRate = hasSmartEcoManagementPerk
                ? 0.65f
                : (balance != null ? balance.baseOfflineOverflowRate : 0.40f);

            res.itemsStoredInBarn = toBarn;
            res.overflowItemsConverted = overflow;
            res.passiveOverflowCash = Math.Round(overflow * unitMarketValue * overflowRate);
            return res;
        }
    }
}
