using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class CropPlot : MonoBehaviour
    {
        [SerializeField] private ProductSO cropProduct;
        [SerializeField] private GameObject stage1Visual;
        [SerializeField] private GameObject stage2Visual;
        [SerializeField] private GameObject stage3Visual;
        [SerializeField] private Transform swayRoot;
        [SerializeField] private TMP_Text worldStatusLabel;
        [SerializeField] private float harvestRadius = 2.6f;
        [SerializeField] private float harvestCooldown = 0.22f;

        private BuildableSlot _parentSlot;
        private float _growthTimer;
        private float _harvestCooldownTimer;
        private int _currentStage = 1;
        private float _swayOffset;

        public bool IsReadyToHarvest => _currentStage >= 3;
        public ProductSO CropProduct => cropProduct;
        public int PlotLevel => _parentSlot != null ? _parentSlot.Level : 1;

        public float EffectiveCycleSeconds
        {
            get
            {
                float baseCycle = cropProduct != null ? Mathf.Max(0.8f, cropProduct.baseCycleSeconds) : 3.0f;
                float speedMult = 1f + 0.15f * (PlotLevel - 1);
                return Mathf.Max(0.65f, baseCycle / speedMult);
            }
        }

        public int YieldPerHarvest
        {
            get
            {
                int lv = PlotLevel;
                if (lv >= 10) return 4;
                if (lv >= 6) return 3;
                if (lv >= 3) return 2;
                return 1;
            }
        }

        private void Awake()
        {
            _parentSlot = GetComponentInParent<BuildableSlot>();
            _swayOffset = (transform.position.x * 0.7f) + (transform.position.z * 0.5f);
        }

        private void OnEnable()
        {
            if (_parentSlot == null)
                _parentSlot = GetComponentInParent<BuildableSlot>();
            GameEvents.OnBuildingSlotChanged += HandleSlotChanged;

            // Ready almost immediately when newly built or started so player gets instant gratification!
            _growthTimer = EffectiveCycleSeconds * 0.85f;
            UpdateVisualStage(true);
        }

        private void OnDisable()
        {
            GameEvents.OnBuildingSlotChanged -= HandleSlotChanged;
        }

        private void HandleSlotChanged(string changedId)
        {
            if (_parentSlot != null && _parentSlot.SlotId == changedId)
                UpdateVisualStage(true);
        }

        private void Update()
        {
            if (cropProduct == null) return;

            if (_currentStage < 3)
            {
                _growthTimer += Time.deltaTime;
                UpdateVisualStage(false);
            }

            if (swayRoot != null)
            {
                float angle = Mathf.Sin(Time.time * 2.2f + _swayOffset) * (_currentStage == 3 ? 4.5f : 2.0f);
                swayRoot.localRotation = Quaternion.Euler(angle, 0f, angle * 0.6f);
            }

            if (_currentStage >= 3)
            {
                _harvestCooldownTimer -= Time.deltaTime;
                if (_harvestCooldownTimer <= 0f)
                    TryAutoHarvestByFarmer();
            }
        }

        private void TryAutoHarvestByFarmer()
        {
            var farmer = FarmerController.Active;
            if (farmer == null || farmer.CarryStack == null) return;

            float distSq = (farmer.transform.position - transform.position).sqrMagnitude;
            if (distSq > harvestRadius * harvestRadius) return;

            if (HarvestInto(farmer.CarryStack))
                _harvestCooldownTimer = harvestCooldown;
        }

        public bool HarvestInto(CarryStackController targetStack)
        {
            if (_currentStage < 3 || cropProduct == null || targetStack == null || !targetStack.CanAccept(cropProduct))
                return false;

            int yieldCount = YieldPerHarvest;
            int pushed = 0;
            for (int i = 0; i < yieldCount; i++)
            {
                if (targetStack.TryPush(cropProduct))
                    pushed++;
                else
                    break;
            }

            if (pushed <= 0)
                return false;

            _growthTimer = 0f;
            UpdateVisualStage(true);
            TweenHelper.PunchScale(transform, transform.localScale, 0.10f, 0.18f);

            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.AddXp(pushed);

            GameEvents.RaiseProductHarvested(cropProduct.id, pushed);
            return true;
        }

        private void UpdateVisualStage(bool force)
        {
            float cycle = EffectiveCycleSeconds;
            float ratio = Mathf.Clamp01(_growthTimer / cycle);

            int nextStage = ratio >= 1f ? 3 : (ratio >= 0.45f ? 2 : 1);
            if (!force && nextStage == _currentStage)
                return;

            _currentStage = nextStage;
            if (stage1Visual != null) stage1Visual.SetActive(_currentStage == 1);
            if (stage2Visual != null) stage2Visual.SetActive(_currentStage == 2);
            if (stage3Visual != null) stage3Visual.SetActive(_currentStage == 3);

            if (worldStatusLabel != null && cropProduct != null)
            {
                int yieldAmt = YieldPerHarvest;
                string yieldTag = yieldAmt > 1 ? $" x{yieldAmt}" : "";
                worldStatusLabel.text = _currentStage >= 3
                    ? $"{cropProduct.displayNameTr} Sv.{PlotLevel}\nHazır!{yieldTag}"
                    : $"{cropProduct.displayNameTr} Sv.{PlotLevel}";
            }
        }
    }
}
