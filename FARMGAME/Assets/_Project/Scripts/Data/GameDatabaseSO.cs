using UnityEngine;

namespace EcoFarm
{
    [CreateAssetMenu(menuName = "EcoFarm/Game Database", fileName = "GameDatabaseSO")]
    public class GameDatabaseSO : ScriptableObject
    {
        public EconomyBalanceSO balance;
        public ProductSO[] products;
        public BuildingSO[] buildings;
        public ParcelSO[] parcels;
        public StoneShopItemSO[] stoneShopItems;
        public BoostPackageSO[] boostPackages;
        public QuestSO[] quests;

        public ProductSO GetProduct(string id)
        {
            if (string.IsNullOrEmpty(id) || products == null) return null;
            for (int i = 0; i < products.Length; i++)
            {
                if (products[i] != null && products[i].id == id)
                    return products[i];
            }
            return null;
        }

        public ParcelSO GetParcel(int parcelIndex)
        {
            if (parcels == null) return null;
            for (int i = 0; i < parcels.Length; i++)
            {
                if (parcels[i] != null && parcels[i].parcelIndex == parcelIndex)
                    return parcels[i];
            }
            return null;
        }

        public BuildingSO GetBuilding(string id)
        {
            if (string.IsNullOrEmpty(id) || buildings == null) return null;
            for (int i = 0; i < buildings.Length; i++)
            {
                if (buildings[i] != null && buildings[i].id == id)
                    return buildings[i];
            }
            return null;
        }
    }
}
