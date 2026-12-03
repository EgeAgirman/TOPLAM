using System;

namespace EcoFarm
{
    public static class EconomyCalculator
    {
        public static double GetEraMultiplier(int currentEra, EconomyBalanceSO balance = null)
        {
            int idx = Math.Max(0, currentEra - 1);
            if (balance != null && balance.eraMultipliers != null && balance.eraMultipliers.Length > 0)
            {
                int clamped = Math.Min(idx, balance.eraMultipliers.Length - 1);
                return balance.eraMultipliers[clamped];
            }

            if (currentEra >= 3) return 5.0;
            if (currentEra == 2) return 2.2;
            return 1.0;
        }

        public static double GetRebirthMultiplier(int rebirthCount)
        {
            if (rebirthCount <= 0) return 1.0;
            return 1.0 + (0.75 * rebirthCount) + (0.25 * Math.Pow(rebirthCount, 1.35));
        }

        public static double GetTruckChannelMultiplier(int truckProfitLevel, EconomyBalanceSO balance = null)
        {
            double minBonus = balance != null ? balance.pcTruckBonusMin : 1.40;
            double maxBonus = balance != null ? balance.pcTruckBonusMax : 1.60;
            int lvl = Math.Max(1, truckProfitLevel);
            double value = minBonus + 0.02 * (lvl - 1);
            return value > maxBonus ? maxBonus : value;
        }

        public static double CalculateFinalSaleValue(
            double basePrice,
            int currentEra,
            int rebirthCount,
            bool hasOrganicCertificate,
            bool isCashBoostActive,
            double channelMultiplier = 1.0,
            EconomyBalanceSO balance = null)
        {
            double mEra = GetEraMultiplier(currentEra, balance);
            double mRebirth = GetRebirthMultiplier(rebirthCount);
            double mStoneSale = hasOrganicCertificate ? 1.25 : 1.0;
            double mBoostCash = isCashBoostActive ? 2.0 : 1.0;
            return basePrice * mEra * mRebirth * mStoneSale * mBoostCash * channelMultiplier;
        }

        public static double CalculateUpgradeCost(double baseCost, float growthRate, int level)
        {
            int lvl = Math.Max(1, level);
            return Math.Round(baseCost * Math.Pow(growthRate, lvl - 1));
        }

        public static float CalculateOutputSpeedMultiplier(int level, float perLevelBonus = 0.20f)
        {
            int lvl = Math.Max(1, level);
            return 1.0f + perLevelBonus * (lvl - 1);
        }

        public static int CalculateBarnCapacity(int barnLevel, bool hasExpandedShelvesPerk = false)
        {
            int lvl = Math.Max(1, barnLevel);
            double baseCap = 40.0 + 25.0 * (lvl - 1);
            if (hasExpandedShelvesPerk)
                baseCap *= 1.35;
            return (int)Math.Round(baseCap);
        }

        public static double CalculateWorkerHireCost(int workerOneBasedIndex, EconomyBalanceSO balance = null)
        {
            double baseCost = balance != null ? balance.workerBaseCost : 120.0;
            double growth = balance != null ? balance.workerCostGrowth : 1.65;
            int k = Math.Max(1, workerOneBasedIndex);
            return Math.Round(baseCost * Math.Pow(growth, k - 1));
        }

        public static int CalculateXpNeeded(int level)
        {
            int lvl = Math.Max(1, level);
            return (int)Math.Round(100.0 * Math.Pow(1.28, lvl - 1));
        }

        public static double CalculateRebirthThreshold(int currentRebirthCount, EconomyBalanceSO balance = null)
        {
            double first = balance != null ? balance.firstRebirthCashThreshold : 250000.0;
            double expBase = balance != null ? balance.rebirthThresholdExponentBase : 6.0;
            int n = Math.Max(0, currentRebirthCount);
            return first * Math.Pow(expBase, n);
        }
    }
}
