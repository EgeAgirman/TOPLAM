using UnityEngine;

namespace EcoFarm
{
    public enum BoostType
    {
        Speed2x,
        Cash2x,
        InstantCash
    }

    [CreateAssetMenu(menuName = "EcoFarm/Boost Package", fileName = "SO_Boost_New")]
    public class BoostPackageSO : ScriptableObject
    {
        public string id;
        public BoostType boostType;
        public int emeraldCost = 10;
        public int durationMinutes = 5;
        public bool eligibleForRewardedAd;
    }
}
