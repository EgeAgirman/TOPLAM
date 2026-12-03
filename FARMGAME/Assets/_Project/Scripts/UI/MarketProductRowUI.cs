using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class MarketProductRowUI : MonoBehaviour
    {
        [SerializeField] private ProductSO product;
        [SerializeField] private TMP_Text nameAndStockText;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private UnityEngine.UI.Button sellOneButton;
        [SerializeField] private UnityEngine.UI.Button sellAllButton;

        private void Awake()
        {
            if (sellOneButton != null)
                sellOneButton.onClick.AddListener(OnSellOneClicked);
            if (sellAllButton != null)
                sellAllButton.onClick.AddListener(OnSellAllClicked);
        }

        public void Bind(ProductSO targetProduct)
        {
            product = targetProduct;
            Refresh();
        }

        public void Refresh()
        {
            if (product == null) return;

            int stock = BarnStorage.Instance != null ? BarnStorage.Instance.GetCount(product.id) : 0;
            double unitPrice = MarketStallManager.Instance != null
                ? MarketStallManager.Instance.GetUnitMarketPrice(product)
                : product.baseMarketPrice;

            if (nameAndStockText != null)
                nameAndStockText.text = $"{product.displayNameTr}   <color=#5C3D28>Stok: {stock}</color>";
            if (priceText != null)
                priceText.text = $"{BigNumberFormatter.Format(unitPrice)} Para/ad";

            bool canSell = stock > 0 && (MarketStallManager.Instance == null || !MarketStallManager.Instance.IsSelling);
            if (sellOneButton != null)
                sellOneButton.interactable = canSell;
            if (sellAllButton != null)
                sellAllButton.interactable = canSell;
        }

        private void OnSellOneClicked()
        {
            if (product != null && MarketStallManager.Instance != null)
                MarketStallManager.Instance.TryStartSale(product, 1);
        }

        private void OnSellAllClicked()
        {
            if (product == null || BarnStorage.Instance == null || MarketStallManager.Instance == null)
                return;
            int all = BarnStorage.Instance.GetCount(product.id);
            if (all > 0)
                MarketStallManager.Instance.TryStartSale(product, all);
        }
    }
}
