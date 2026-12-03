using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class BarnStorage : MonoBehaviour
    {
        public static BarnStorage Instance { get; private set; }
        public static void ResetStatic() => Instance = null;

        [SerializeField] private float dropRadius = 3.8f;
        [SerializeField] private float unloadInterval = 0.14f;
        [SerializeField] private TMP_Text worldStatusLabel;

        private BuildableSlot _parentSlot;
        private float _unloadTimer;

        private SaveData Save => SaveManager.Instance != null ? SaveManager.Instance.Data : null;

        public int BarnLevel
        {
            get
            {
                if (_parentSlot != null)
                    return Mathf.Max(1, _parentSlot.Level);
                return Save != null ? Mathf.Max(1, Save.barnLevel) : 1;
            }
        }

        public int Capacity
        {
            get
            {
                bool hasPerk = Save != null && Save.purchasedStoneItems != null && Save.purchasedStoneItems.Contains("stone_barn_shelves");
                return EconomyCalculator.CalculateBarnCapacity(BarnLevel, hasPerk);
            }
        }

        public int TotalStored
        {
            get
            {
                if (Save == null || Save.barnItems == null) return 0;
                int sum = 0;
                for (int i = 0; i < Save.barnItems.Count; i++)
                    sum += Mathf.Max(0, Save.barnItems[i].amount);
                return sum;
            }
        }

        public int FreeSpace => Mathf.Max(0, Capacity - TotalStored);

        private void Awake()
        {
            _parentSlot = GetComponentInParent<BuildableSlot>();
        }

        private void OnEnable()
        {
            Instance = this;
            if (_parentSlot == null)
                _parentSlot = GetComponentInParent<BuildableSlot>();

            GameEvents.OnBarnInventoryChanged += RefreshLabel;
            GameEvents.OnBuildingSlotChanged += HandleSlotChanged;
            RefreshLabel();
            GameEvents.RaiseBarnInventoryChanged();
        }

        private void OnDisable()
        {
            if (Instance == this)
                Instance = null;
            GameEvents.OnBarnInventoryChanged -= RefreshLabel;
            GameEvents.OnBuildingSlotChanged -= HandleSlotChanged;
            GameEvents.RaiseBarnInventoryChanged();
        }

        private void Start()
        {
            AppBootstrap.EnsureInitialized();
            RefreshLabel();
        }

        private void HandleSlotChanged(string slotId)
        {
            if (_parentSlot != null && _parentSlot.SlotId == slotId)
                RefreshLabel();
        }

        private void Update()
        {
            var farmer = FarmerController.Active;
            if (farmer == null || farmer.CarryStack == null || farmer.CarryStack.IsEmpty)
                return;

            float distSq = (farmer.transform.position - transform.position).sqrMagnitude;
            if (distSq > dropRadius * dropRadius)
                return;

            _unloadTimer -= Time.deltaTime;
            if (_unloadTimer > 0f)
                return;

            if (FreeSpace <= 0)
            {
                _unloadTimer = 1.0f;
                GameEvents.RaiseToastMessage("Ambar dolu! Pazar'dan ürün sat veya Ambarı geliştir.");
                return;
            }

            if (farmer.CarryStack.TryPopAny(out ProductSO product) && product != null)
            {
                float speedBoost = 1f + 0.10f * (BarnLevel - 1);
                _unloadTimer = Mathf.Max(0.05f, unloadInterval / speedBoost);
                AddProduct(product.id, 1, false);
                TweenHelper.PunchScale(transform, transform.localScale, 0.08f, 0.15f);
            }
        }

        public int GetCount(string productId)
        {
            if (Save == null || Save.barnItems == null || string.IsNullOrEmpty(productId))
                return 0;

            for (int i = 0; i < Save.barnItems.Count; i++)
            {
                if (Save.barnItems[i].productId == productId)
                    return Save.barnItems[i].amount;
            }
            return 0;
        }

        public int AddProduct(string productId, int amount, bool saveImmediately = false)
        {
            if (Save == null || string.IsNullOrEmpty(productId) || amount <= 0)
                return 0;

            int canFit = Mathf.Min(amount, FreeSpace);
            if (canFit <= 0)
                return 0;

            for (int i = 0; i < Save.barnItems.Count; i++)
            {
                if (Save.barnItems[i].productId == productId)
                {
                    var entry = Save.barnItems[i];
                    entry.amount += canFit;
                    Save.barnItems[i] = entry;
                    NotifyChanged(saveImmediately);
                    return canFit;
                }
            }

            Save.barnItems.Add(new InventoryEntryData { productId = productId, amount = canFit });
            NotifyChanged(saveImmediately);
            return canFit;
        }

        public bool TryRemoveProduct(string productId, int amount, bool saveImmediately = false)
        {
            if (Save == null || Save.barnItems == null || string.IsNullOrEmpty(productId) || amount <= 0)
                return false;

            for (int i = 0; i < Save.barnItems.Count; i++)
            {
                if (Save.barnItems[i].productId == productId)
                {
                    if (Save.barnItems[i].amount < amount)
                        return false;

                    var entry = Save.barnItems[i];
                    entry.amount -= amount;
                    if (entry.amount <= 0)
                        Save.barnItems.RemoveAt(i);
                    else
                        Save.barnItems[i] = entry;

                    NotifyChanged(saveImmediately);
                    return true;
                }
            }

            return false;
        }

        private void NotifyChanged(bool immediateSave)
        {
            GameEvents.RaiseBarnInventoryChanged();
            if (SaveManager.Instance != null)
            {
                if (immediateSave)
                    SaveManager.Instance.SaveNow();
                else
                    SaveManager.Instance.MarkDirty();
            }
        }

        private void RefreshLabel()
        {
            if (worldStatusLabel != null)
                worldStatusLabel.text = $"Ambar Sv.{BarnLevel}\n{TotalStored}/{Capacity}";
        }
    }
}
