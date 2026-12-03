using UnityEngine;

namespace EcoFarm
{
    public enum BuildingType
    {
        Farmhouse,
        BarnSilo,
        CropPlot,
        Mill,
        Bakery,
        Greenhouse,
        JuiceWorkshop,
        Market,
        FarmPC,
        LoadingDock,
        StoneQuarry
    }

    [CreateAssetMenu(menuName = "EcoFarm/Building", fileName = "SO_Bld_New")]
    public class BuildingSO : ScriptableObject
    {
        public string id;
        public string displayNameTr;
        public BuildingType type;
        public GameObject era1Prefab;
        public GameObject era2Prefab;
        public GameObject era3Prefab;
        public ProductSO producedProduct;
        public double baseUpgradeCost = 100.0;
        public float costGrowthRate = 1.22f;
        public float outputPerLevelBonus = 0.20f;
        public int maxLevel = 25;

        public GameObject GetPrefabForEra(int era)
        {
            if (era >= 3 && era3Prefab != null) return era3Prefab;
            if (era >= 2 && era2Prefab != null) return era2Prefab;
            return era1Prefab;
        }
    }
}
