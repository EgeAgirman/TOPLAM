using System;
using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class StarterSellBox : MonoBehaviour
    {
        [SerializeField] private float sellRadius = 2.6f;
        [SerializeField] private float unloadInterval = 0.15f;
        [SerializeField] private TMP_Text worldLabel;

        private float _timer;
        private Vector3 _baseScale;

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        private void Start()
        {
            AppBootstrap.EnsureInitialized();
            if (worldLabel != null)
                worldLabel.text = "Köy Sipariş Kutusu\nAnında Sat (1x)";
        }

        private void Update()
        {
            var farmer = FarmerController.Active;
            if (farmer == null || farmer.CarryStack == null || farmer.CarryStack.IsEmpty)
                return;

            float distSq = (farmer.transform.position - transform.position).sqrMagnitude;
            if (distSq > sellRadius * sellRadius)
                return;

            _timer -= Time.deltaTime;
            if (_timer > 0f)
                return;

            if (farmer.CarryStack.TryPopAny(out ProductSO product) && product != null)
            {
                _timer = unloadInterval;
                var save = SaveManager.Instance != null ? SaveManager.Instance.Data : null;
                var db = AppBootstrap.Instance != null ? AppBootstrap.Instance.Database : null;
                var balance = db != null ? db.balance : null;
                int era = save != null ? save.currentEra : 1;
                int rebirths = save != null ? save.rebirthCount : 0;

                double value = Math.Round(EconomyCalculator.CalculateFinalSaleValue(
                    product.baseMarketPrice, era, rebirths, false, false, 1.0, balance));

                if (CurrencyManager.Instance != null)
                {
                    CurrencyManager.Instance.AddCash(value, false);
                    CurrencyManager.Instance.AddXp(1);
                }

                SaveManager.Instance?.MarkDirty();
                TweenHelper.PunchScale(transform, _baseScale, 0.12f, 0.16f);
            }
        }
    }
}
