using UnityEngine;

namespace EcoFarm
{
    public enum ProductCategory
    {
        RawCrop,
        ProcessedCrop,
        GreenhouseCrop,
        ProcessedGreenhouse
    }

    [CreateAssetMenu(menuName = "EcoFarm/Product", fileName = "SO_Prod_New")]
    public class ProductSO : ScriptableObject
    {
        public string id;
        public string displayNameTr;
        public ProductCategory category;
        public Sprite icon;
        public GameObject carriedPropPrefab;
        public double baseMarketPrice = 5.0;
        public float baseCycleSeconds = 4.0f;
        public int xpOnDeliver = 2;
        public ProductSO inputProduct;
        public int inputAmount;
    }
}
