using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class MarketSheetView : MonoBehaviour
    {
        [SerializeField] private GameObject lockedNoticeRoot;
        [SerializeField] private TMP_Text lockedNoticeText;
        [SerializeField] private UnityEngine.UI.Button buildMarketNowButton;
        [SerializeField] private TMP_Text buildMarketNowButtonText;

        [SerializeField] private GameObject unlockedMarketRoot;
        [SerializeField] private MarketProductRowUI[] rows;
        [SerializeField] private TMP_Text saleStatusText;
        [SerializeField] private UnityEngine.UI.Image saleProgressBarFill;
        [SerializeField] private UnityEngine.UI.Button collectCashButton;
        [SerializeField] private TMP_Text collectCashButtonText;

        private void Awake()
        {
            if (collectCashButton != null)
                collectCashButton.onClick.AddListener(OnCollectClicked);
            if (buildMarketNowButton != null)
                buildMarketNowButton.onClick.AddListener(OnBuildMarketNowClicked);
        }

        private void OnEnable()
        {
            GameEvents.OnCashChanged += OnCashChanged;
            GameEvents.OnBarnInventoryChanged += RefreshAll;
            GameEvents.OnMarketCashReadyChanged += OnReadyCashChanged;
            GameEvents.OnBuildingSlotChanged += OnSlotChanged;
            RefreshAll();
        }

        private void OnDisable()
        {
            GameEvents.OnCashChanged -= OnCashChanged;
            GameEvents.OnBarnInventoryChanged -= RefreshAll;
            GameEvents.OnMarketCashReadyChanged -= OnReadyCashChanged;
            GameEvents.OnBuildingSlotChanged -= OnSlotChanged;
        }

        private void Update()
        {
            RefreshDynamicSaleState();
        }

        private void OnCashChanged(double _) => RefreshAll();
        private void OnReadyCashChanged(double _) => RefreshAll();
        private void OnSlotChanged(string _) => RefreshAll();

        public void RefreshAll()
        {
            var marketSlot = BuildableSlot.FindById("slot_market");
            bool marketUnlocked = MarketStallManager.Instance != null || (marketSlot != null && marketSlot.IsUnlocked);

            if (lockedNoticeRoot != null)
                lockedNoticeRoot.SetActive(!marketUnlocked);
            if (unlockedMarketRoot != null)
                unlockedMarketRoot.SetActive(marketUnlocked);

            if (!marketUnlocked)
            {
                double cost = marketSlot != null ? marketSlot.UnlockCostCash : 20.0;
                double cash = CurrencyManager.Instance != null ? CurrencyManager.Instance.Cash : 0.0;
                if (lockedNoticeText != null)
                    lockedNoticeText.text = $"<b>Pazar Alanı Henüz Kurulmadı</b>\n\nTarla #1'den biçtiğin Buğdayları Köy Sipariş Kutusu'nda satarak {BigNumberFormatter.Format(cost)} Para biriktir ve Pazar Alanı'nı aç!\n(Pazar açıldığında tüm ürünleri 1.25x+ bonus fiyatla satarsın.)";
                if (buildMarketNowButton != null)
                    buildMarketNowButton.interactable = cash + 1e-6 >= cost;
                if (buildMarketNowButtonText != null)
                    buildMarketNowButtonText.text = $"Pazar Alanı'nı İnşa Et ({BigNumberFormatter.Format(cost)} Para)";
                return;
            }

            if (rows != null)
            {
                for (int i = 0; i < rows.Length; i++)
                {
                    if (rows[i] != null)
                        rows[i].Refresh();
                }
            }
            RefreshDynamicSaleState();
        }

        private void RefreshDynamicSaleState()
        {
            var mgr = MarketStallManager.Instance;
            if (mgr == null) return;

            if (saleProgressBarFill != null)
                saleProgressBarFill.fillAmount = mgr.IsSelling ? mgr.SaleProgress01 : 0f;

            if (saleStatusText != null)
            {
                string barnNote = BarnStorage.Instance == null ? " (Ambar kilitli: Ürünü sırtında Pazar'a götür veya Ambar'ı aç!)" : "";
                if (mgr.IsSelling)
                    saleStatusText.text = $"Pazar Sv.{mgr.MarketLevel} ({mgr.MarketBonusMultiplier:0.00}x) • Satılıyor: {mgr.ActiveSaleLabel} ({mgr.RemainingSaleSeconds:0.0} sn)";
                else if (mgr.ReadyCashToCollect > 0.0)
                    saleStatusText.text = $"Pazar Sv.{mgr.MarketLevel} • Satış bitti! Kasadaki Parayı topla.";
                else
                    saleStatusText.text = $"Pazar Sv.{mgr.MarketLevel} ({mgr.MarketBonusMultiplier:0.00}x Bonus){barnNote}";
            }

            double ready = mgr.ReadyCashToCollect;
            if (collectCashButton != null)
                collectCashButton.interactable = ready > 0.0;
            if (collectCashButtonText != null)
                collectCashButtonText.text = ready > 0.0
                    ? $"Kasadan Topla (+{BigNumberFormatter.Format(ready)} Para)"
                    : "Kasa Boş (0 Para)";
        }

        private void OnCollectClicked()
        {
            if (MarketStallManager.Instance != null)
            {
                MarketStallManager.Instance.CollectReadyCash();
                RefreshAll();
            }
        }

        private void OnBuildMarketNowClicked()
        {
            var marketSlot = BuildableSlot.FindById("slot_market");
            if (marketSlot != null && marketSlot.TryUnlock())
                RefreshAll();
        }
    }
}
