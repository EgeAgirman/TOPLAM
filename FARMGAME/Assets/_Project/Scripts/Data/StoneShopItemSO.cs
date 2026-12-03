using UnityEngine;

namespace EcoFarm
{
    public enum StonePerkType
    {
        HarvestSpeed,
        BarnCapacity,
        AutoQuarry,
        CropGrowthSpeed,
        TruckSpeed,
        SaleValue,
        ProcessingSpeed,
        OfflineOverflowRate
    }

    [CreateAssetMenu(menuName = "EcoFarm/Stone Shop Item", fileName = "SO_Stone_New")]
    public class StoneShopItemSO : ScriptableObject
    {
        public string id;
        public string titleTr;
        public string descriptionTr;
        public Sprite icon;
        public int stoneCost = 15;
        public StonePerkType perkType;
        public float bonusValue = 0.20f;
        public int requiredEra = 1;
    }
}
