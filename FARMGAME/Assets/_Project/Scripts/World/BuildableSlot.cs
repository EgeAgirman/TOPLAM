using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class BuildableSlot : MonoBehaviour
    {
        private static readonly List<BuildableSlot> RegisteredSlots = new List<BuildableSlot>(24);
        public static IReadOnlyList<BuildableSlot> AllSlots => RegisteredSlots;
        public static void ResetStatic() => RegisteredSlots.Clear();

        [SerializeField] private string slotId = "slot_plot_01";
        [SerializeField] private string displayNameTr = "Buğday Tarlası #1";
        [SerializeField] private string perkSummaryTr = "Büyüme hızı +%15 & bereket";
        [SerializeField] private int parentParcelIndex = 1;
        [SerializeField] private int sortOrder = 10;
        [SerializeField] private bool startsUnlocked = false;
        [SerializeField] private double unlockCostCash = 20.0;
        [SerializeField] private double baseUpgradeCost = 25.0;
        [SerializeField] private float upgradeCostGrowth = 1.22f;
        [SerializeField] private int maxLevel = 15;

        [Header("Visual Roots")]
        [SerializeField] private GameObject lockedPadRoot;
        [SerializeField] private Transform buyPadPoint;
        [SerializeField] private TMP_Text lockedPriceLabel;
        [SerializeField] private GameObject builtContentRoot;
        [SerializeField] private float padBuyRadius = 2.4f;

        private bool _isUnlocked;
        private int _level = 1;
        private float _padStayTimer;

        public string SlotId => slotId;
        public string DisplayNameTr => displayNameTr;
        public string PerkSummaryTr => perkSummaryTr;
        public int ParentParcelIndex => parentParcelIndex;
        public int SortOrder => sortOrder;
        public bool IsUnlocked => _isUnlocked;
        public int Level => _level;
        public int MaxLevel => maxLevel;
        public bool IsMaxLevel => _level >= maxLevel;
        public double UnlockCostCash => unlockCostCash;

        private void OnEnable()
        {
            if (!RegisteredSlots.Contains(this))
            {
                RegisteredSlots.Add(this);
                RegisteredSlots.Sort((a, b) => a.sortOrder.CompareTo(b.sortOrder));
            }
        }

        private void OnDisable()
        {
            RegisteredSlots.Remove(this);
        }

        private void Start()
        {
            AppBootstrap.EnsureInitialized();
            SyncFromSave(false);
        }

        private void Update()
        {
            if (_isUnlocked) return;

            var farmer = FarmerController.Active;
            if (farmer == null) return;

            Vector3 checkPos = buyPadPoint != null ? buyPadPoint.position : transform.position;
            float distSq = (farmer.transform.position - checkPos).sqrMagnitude;
            if (distSq <= padBuyRadius * padBuyRadius)
            {
                _padStayTimer += Time.deltaTime;
                if (_padStayTimer >= 0.45f)
                {
                    _padStayTimer = 0f;
                    TryUnlock();
                }
            }
            else
            {
                _padStayTimer = 0f;
            }
        }

        public static BuildableSlot FindById(string id)
        {
            for (int i = 0; i < RegisteredSlots.Count; i++)
            {
                if (RegisteredSlots[i] != null && RegisteredSlots[i].slotId == id)
                    return RegisteredSlots[i];
            }
            return null;
        }

        public double GetNextUpgradeCost()
        {
            return EconomyCalculator.CalculateUpgradeCost(baseUpgradeCost, upgradeCostGrowth, _level);
        }

        public bool IsParentParcelUnlocked()
        {
            if (parentParcelIndex <= 1) return true;
            var save = SaveManager.Instance != null ? SaveManager.Instance.Data : null;
            return save != null && save.unlockedParcels != null && save.unlockedParcels.Contains(parentParcelIndex);
        }

        public bool TryUnlock()
        {
            if (_isUnlocked || CurrencyManager.Instance == null)
                return false;

            if (!IsParentParcelUnlocked())
            {
                GameEvents.RaiseToastMessage($"Önce Parsel {parentParcelIndex}'i açmalısın!");
                return false;
            }

            if (!CurrencyManager.Instance.TrySpendCash(unlockCostCash, false))
            {
                GameEvents.RaiseToastMessage($"{displayNameTr} için {BigNumberFormatter.Format(unlockCostCash)} Para gerekli.");
                return false;
            }

            var save = SaveManager.Instance.Data;
            if (save.unlockedBuildingSlots == null)
                save.unlockedBuildingSlots = new List<string>();
            if (!save.unlockedBuildingSlots.Contains(slotId))
                save.unlockedBuildingSlots.Add(slotId);

            SetSavedLevel(save, 1);
            SaveManager.Instance.SaveNow();

            _level = 1;
            ApplyState(true, true);
            CurrencyManager.Instance.AddXp(12);
            GameEvents.RaiseBuildingSlotChanged(slotId);
            GameEvents.RaiseToastMessage($"{displayNameTr} inşa edildi!");
            return true;
        }

        public bool TryUpgrade()
        {
            if (!_isUnlocked || IsMaxLevel || CurrencyManager.Instance == null)
                return false;

            double cost = GetNextUpgradeCost();
            if (!CurrencyManager.Instance.TrySpendCash(cost, false))
            {
                GameEvents.RaiseToastMessage($"Geliştirme için {BigNumberFormatter.Format(cost)} Para gerekli.");
                return false;
            }

            _level++;
            var save = SaveManager.Instance.Data;
            SetSavedLevel(save, _level);
            if (slotId == "slot_barn")
                save.barnLevel = _level;

            SaveManager.Instance.SaveNow();
            ApplyVisualLevelScale(true);
            CurrencyManager.Instance.AddXp(8);
            GameEvents.RaiseBuildingSlotChanged(slotId);
            if (slotId == "slot_barn")
                GameEvents.RaiseBarnInventoryChanged();

            GameEvents.RaiseToastMessage($"{displayNameTr} Sv.{_level} oldu!");
            return true;
        }

        public void SyncFromSave(bool animate)
        {
            var save = SaveManager.Instance != null ? SaveManager.Instance.Data : null;
            if (save != null && save.unlockedBuildingSlots == null)
                save.unlockedBuildingSlots = new List<string>();

            if (startsUnlocked && save != null && !save.unlockedBuildingSlots.Contains(slotId))
                save.unlockedBuildingSlots.Add(slotId);

            bool unlocked = startsUnlocked || (save != null && save.unlockedBuildingSlots.Contains(slotId));
            _level = ReadSavedLevel(save);
            if (slotId == "slot_barn" && save != null)
                save.barnLevel = _level;

            ApplyState(unlocked, animate);
        }

        private void ApplyState(bool unlocked, bool animate)
        {
            _isUnlocked = unlocked;
            if (lockedPadRoot != null)
                lockedPadRoot.SetActive(!unlocked);

            if (!unlocked && lockedPriceLabel != null)
                lockedPriceLabel.text = $"{displayNameTr}\nİnşa Et: {BigNumberFormatter.Format(unlockCostCash)} Para";

            if (builtContentRoot != null)
            {
                builtContentRoot.SetActive(unlocked);
                ApplyVisualLevelScale(animate && unlocked);
            }
        }

        private void ApplyVisualLevelScale(bool punch)
        {
            if (builtContentRoot == null) return;
            float mult = 1f + Mathf.Min(0.22f, (_level - 1) * 0.022f);
            Vector3 targetScale = Vector3.one * mult;
            builtContentRoot.transform.localScale = targetScale;
            if (punch)
                TweenHelper.PunchScale(builtContentRoot.transform, targetScale, 0.14f, 0.24f);
        }

        private int ReadSavedLevel(SaveData save)
        {
            if (save == null || save.buildingLevels == null) return 1;
            for (int i = 0; i < save.buildingLevels.Count; i++)
            {
                if (save.buildingLevels[i].buildingInstanceId == slotId)
                    return Mathf.Clamp(save.buildingLevels[i].level, 1, maxLevel);
            }
            return 1;
        }

        private void SetSavedLevel(SaveData save, int lvl)
        {
            if (save == null) return;
            if (save.buildingLevels == null)
                save.buildingLevels = new List<BuildingLevelData>();

            for (int i = 0; i < save.buildingLevels.Count; i++)
            {
                if (save.buildingLevels[i].buildingInstanceId == slotId)
                {
                    save.buildingLevels[i] = new BuildingLevelData { buildingInstanceId = slotId, level = lvl };
                    return;
                }
            }

            save.buildingLevels.Add(new BuildingLevelData { buildingInstanceId = slotId, level = lvl });
        }
    }
}
