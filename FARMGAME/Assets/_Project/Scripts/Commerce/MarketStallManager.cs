using System;
using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class MarketStallManager : MonoBehaviour
    {
        public static MarketStallManager Instance { get; private set; }
        public static void ResetStatic() => Instance = null;

        [SerializeField] private float baseSaleDurationSeconds = 4.5f;
        [SerializeField] private float cashBoxCollectRadius = 3.6f;
        [SerializeField] private TMP_Text worldStatusLabel;

        private BuildableSlot _parentSlot;
        private bool _isSelling;
        private float _saleTimer;
        private double _activeSaleValue;
        private int _activeSaleXp;
        private string _activeProductName;

        private SaveData Save => SaveManager.Instance != null ? SaveManager.Instance.Data : null;

        public int MarketLevel => _parentSlot != null ? Mathf.Max(1, _parentSlot.Level) : 1;
        public double MarketBonusMultiplier => 1.25 + 0.10 * (MarketLevel - 1);
        public float EffectiveSaleDuration => Mathf.Max(1.2f, baseSaleDurationSeconds - 0.30f * (MarketLevel - 1));

        public bool IsSelling => _isSelling;
        public float SaleProgress01 => _isSelling ? Mathf.Clamp01(_saleTimer / EffectiveSaleDuration) : 0f;
        public float RemainingSaleSeconds => _isSelling ? Mathf.Max(0f, EffectiveSaleDuration - _saleTimer) : 0f;
        public string ActiveSaleLabel => _activeProductName;
        public double ReadyCashToCollect => Save != null ? Save.pendingMarketCash : 0.0;

        private void Awake()
        {
            _parentSlot = GetComponentInParent<BuildableSlot>();
        }

        private void OnEnable()
        {
            Instance = this;
            if (_parentSlot == null)
                _parentSlot = GetComponentInParent<BuildableSlot>();
            GameEvents.OnBuildingSlotChanged += HandleSlotChanged;
            RefreshLabel();
        }

        private void OnDisable()
        {
            if (Instance == this)
                Instance = null;
            GameEvents.OnBuildingSlotChanged -= HandleSlotChanged;
        }

        private void Start()
        {
            AppBootstrap.EnsureInitialized();
            RefreshLabel();
            GameEvents.RaiseMarketCashReadyChanged(ReadyCashToCollect);
        }

        private void HandleSlotChanged(string changedId)
        {
            if (_parentSlot != null && _parentSlot.SlotId == changedId)
                RefreshLabel();
        }

        private void Update()
        {
            if (_isSelling)
            {
                float dur = EffectiveSaleDuration;
                _saleTimer += Time.deltaTime;
                if (_saleTimer >= dur)
                {
                    _isSelling = false;
                    _saleTimer = 0f;
                    if (Save != null)
                    {
                        Save.pendingMarketCash += _activeSaleValue;
                        SaveManager.Instance.SaveNow();
                        GameEvents.RaiseMarketCashReadyChanged(Save.pendingMarketCash);
                    }

                    if (CurrencyManager.Instance != null && _activeSaleXp > 0)
                        CurrencyManager.Instance.AddXp(_activeSaleXp);

                    _activeSaleValue = 0.0;
                    _activeSaleXp = 0;
                    TweenHelper.PunchScale(transform, transform.localScale, 0.12f, 0.20f);
                }
                RefreshLabel();
            }

            var farmer = FarmerController.Active;
            if (farmer == null) return;

            float distSq = (farmer.transform.position - transform.position).sqrMagnitude;
            if (distSq > cashBoxCollectRadius * cashBoxCollectRadius) return;

            // 1. Auto-collect ready cash when walking up to the Market Stall
            if (ReadyCashToCollect > 0.0)
                CollectReadyCash();

            // 2. Also allow selling straight from Farmer's CarryStack when standing at Market!
            if (!_isSelling && farmer.CarryStack != null && !farmer.CarryStack.IsEmpty)
            {
                if (farmer.CarryStack.TryPopAny(out ProductSO firstProd) && firstProd != null)
                {
                    int count = 1;
                    while (farmer.CarryStack.TryPopSpecific(firstProd))
                        count++;

                    StartDirectSale(firstProd, count);
                }
            }
        }

        public double GetUnitMarketPrice(ProductSO product)
        {
            if (product == null) return 0.0;
            var save = Save;
            var db = AppBootstrap.Instance != null ? AppBootstrap.Instance.Database : null;
            var balance = db != null ? db.balance : null;
            int era = save != null ? save.currentEra : 1;
            int rebirths = save != null ? save.rebirthCount : 0;
            bool hasCert = save != null && save.purchasedStoneItems != null && save.purchasedStoneItems.Contains("stone_organic_cert");
            return Math.Round(EconomyCalculator.CalculateFinalSaleValue(
                product.baseMarketPrice, era, rebirths, hasCert, false, MarketBonusMultiplier, balance));
        }

        public bool TryStartSale(ProductSO product, int amount, bool instantComplete = false)
        {
            if (product == null || amount <= 0 || BarnStorage.Instance == null)
                return false;

            if (_isSelling && !instantComplete)
            {
                GameEvents.RaiseToastMessage("Tezgâhta aktif satış devam ediyor!");
                return false;
            }

            int inBarn = BarnStorage.Instance.GetCount(product.id);
            int sellCount = Mathf.Min(amount, inBarn);
            if (sellCount <= 0)
                return false;

            if (!BarnStorage.Instance.TryRemoveProduct(product.id, sellCount, false))
                return false;

            StartDirectSale(product, sellCount, instantComplete);
            return true;
        }

        private void StartDirectSale(ProductSO product, int sellCount, bool instantComplete = false)
        {
            double totalValue = GetUnitMarketPrice(product) * sellCount;
            int xp = Mathf.Max(1, product.xpOnDeliver) * sellCount;

            if (instantComplete)
            {
                if (Save != null)
                {
                    Save.pendingMarketCash += totalValue;
                    SaveManager.Instance.SaveNow();
                    GameEvents.RaiseMarketCashReadyChanged(Save.pendingMarketCash);
                }
                if (CurrencyManager.Instance != null)
                    CurrencyManager.Instance.AddXp(xp);
                RefreshLabel();
                return;
            }

            _isSelling = true;
            _saleTimer = 0f;
            _activeSaleValue = totalValue;
            _activeSaleXp = xp;
            _activeProductName = $"{sellCount}x {product.displayNameTr}";
            TweenHelper.PunchScale(transform, transform.localScale, 0.10f, 0.18f);
            SaveManager.Instance?.SaveNow();
            RefreshLabel();
        }

        public double CollectReadyCash()
        {
            if (Save == null || Save.pendingMarketCash <= 0.0 || CurrencyManager.Instance == null)
                return 0.0;

            double amount = Save.pendingMarketCash;
            Save.pendingMarketCash = 0.0;
            CurrencyManager.Instance.AddCash(amount, true);
            GameEvents.RaiseMarketCashReadyChanged(0.0);
            TweenHelper.PunchScale(transform, transform.localScale, 0.14f, 0.22f);
            GameEvents.RaiseToastMessage($"+{BigNumberFormatter.Format(amount)} Para Pazar kasasından toplandı!");
            RefreshLabel();
            return amount;
        }

        private void RefreshLabel()
        {
            if (worldStatusLabel == null) return;
            string bonusTag = $"{MarketBonusMultiplier:0.00}x";
            if (ReadyCashToCollect > 0.0)
                worldStatusLabel.text = $"Pazar Sv.{MarketLevel} ({bonusTag})\nTopla: +{BigNumberFormatter.Format(ReadyCashToCollect)} Para";
            else if (_isSelling)
                worldStatusLabel.text = $"Pazar Sv.{MarketLevel}\n{_activeProductName} ({RemainingSaleSeconds:0.0}sn)";
            else
                worldStatusLabel.text = $"Pazar Sv.{MarketLevel} ({bonusTag})\nÜrünü Getir / Menüden Sat";
        }
    }
}
