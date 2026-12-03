using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class StoneQuarry : MonoBehaviour
    {
        [SerializeField] private float baseCycleSeconds = 14f;
        [SerializeField] private int stonePerCycle = 1;
        [SerializeField] private int baseMaxStoredStone = 5;
        [SerializeField] private float collectRadius = 3.6f;
        [SerializeField] private TMP_Text worldStatusLabel;

        private BuildableSlot _parentSlot;
        private int _storedStone = 2; // 2 ready when built so player gets instant reward!
        private float _timer;
        private float _collectCooldown;

        public int QuarryLevel => _parentSlot != null ? Mathf.Max(1, _parentSlot.Level) : 1;
        public float EffectiveCycleSeconds => Mathf.Max(3.5f, baseCycleSeconds / (1f + 0.15f * (QuarryLevel - 1)));
        public int MaxStoredStone => baseMaxStoredStone + (QuarryLevel - 1) * 2;
        public int StoredStone => _storedStone;

        private void Awake()
        {
            _parentSlot = GetComponentInParent<BuildableSlot>();
        }

        private void OnEnable()
        {
            if (_parentSlot == null)
                _parentSlot = GetComponentInParent<BuildableSlot>();
            GameEvents.OnBuildingSlotChanged += HandleSlotChanged;
            RefreshLabel();
        }

        private void OnDisable()
        {
            GameEvents.OnBuildingSlotChanged -= HandleSlotChanged;
        }

        private void Start()
        {
            AppBootstrap.EnsureInitialized();
            RefreshLabel();
        }

        private void HandleSlotChanged(string changedId)
        {
            if (_parentSlot != null && _parentSlot.SlotId == changedId)
                RefreshLabel();
        }

        private void Update()
        {
            int cap = MaxStoredStone;
            float cycle = EffectiveCycleSeconds;

            if (_storedStone < cap)
            {
                _timer += Time.deltaTime;
                if (_timer >= cycle)
                {
                    _timer -= cycle;
                    _storedStone = Mathf.Min(cap, _storedStone + stonePerCycle);
                    TweenHelper.PunchScale(transform, transform.localScale, 0.08f, 0.20f);
                }
            }
            else
            {
                _timer = 0f;
            }

            RefreshLabel();

            _collectCooldown -= Time.deltaTime;
            if (_storedStone > 0 && _collectCooldown <= 0f)
            {
                var farmer = FarmerController.Active;
                if (farmer != null && (farmer.transform.position - transform.position).sqrMagnitude <= collectRadius * collectRadius)
                    CollectAll();
            }
        }

        public int CollectAll()
        {
            if (_storedStone <= 0) return 0;
            int collected = _storedStone;
            _storedStone = 0;
            _collectCooldown = 0.4f;

            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.AddStone(collected, true);
                CurrencyManager.Instance.AddXp(4 * collected);
            }

            TweenHelper.PunchScale(transform, transform.localScale, 0.14f, 0.22f);
            GameEvents.RaiseToastMessage($"Taş Ocağı: +{collected} Taş toplandı!");
            RefreshLabel();
            return collected;
        }

        private void RefreshLabel()
        {
            if (worldStatusLabel == null) return;
            int cap = MaxStoredStone;
            if (_storedStone >= cap)
                worldStatusLabel.text = $"Taş Ocağı Sv.{QuarryLevel}\nHazır: {_storedStone}/{cap} Taş";
            else
            {
                int rem = Mathf.CeilToInt(Mathf.Max(0f, EffectiveCycleSeconds - _timer));
                worldStatusLabel.text = $"Taş Ocağı Sv.{QuarryLevel}\nHazır: {_storedStone}/{cap} ({rem}sn)";
            }
        }
    }
}
