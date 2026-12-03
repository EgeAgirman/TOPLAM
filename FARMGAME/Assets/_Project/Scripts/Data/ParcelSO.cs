using UnityEngine;

namespace EcoFarm
{
    [CreateAssetMenu(menuName = "EcoFarm/Parcel", fileName = "SO_Parcel_New")]
    public class ParcelSO : ScriptableObject
    {
        public int parcelIndex = 1;
        public string parcelNameTr;
        public double unlockCostCash;
        public int requiredEra = 1;
        public int obstacleCount;
        public int totalStoneFromObstacles;
        public bool unlocksStoneQuarry;
        public BuildingSO[] unlockedBuildings;
    }
}
