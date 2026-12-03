using UnityEngine;

namespace EcoFarm
{
    [CreateAssetMenu(menuName = "EcoFarm/Economy Balance", fileName = "EconomyBalanceSO")]
    public class EconomyBalanceSO : ScriptableObject
    {
        public double[] eraMultipliers = { 1.0, 2.2, 5.0 };
        public float pcTruckBonusMin = 1.40f;
        public float pcTruckBonusMax = 1.60f;
        public double workerBaseCost = 120.0;
        public float workerCostGrowth = 1.65f;
        public int maxWorkers = 12;
        public double firstRebirthCashThreshold = 250000.0;
        public float rebirthThresholdExponentBase = 6.0f;
        public float baseOfflineOverflowRate = 0.40f;
        public float maxOfflineHours = 8.0f;
    }
}
