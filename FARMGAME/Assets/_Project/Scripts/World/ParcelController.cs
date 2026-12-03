using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class ParcelController : MonoBehaviour
    {
        [SerializeField] private int parcelIndexId = 1;
        [SerializeField] private ParcelSO parcelData;
        [SerializeField] private GameObject lockedVisualRoot;
        [SerializeField] private GameObject unlockedContentRoot;
        [SerializeField] private Transform unlockPad;
        [SerializeField] private TMP_Text unlockPriceLabel;
        [SerializeField] private float padUnlockRadius = 2.6f;

        private bool _isUnlocked;
        private float _padStayTimer;

        public ParcelSO ParcelData
        {
            get
            {
                if (parcelData == null)
                {
                    var db = AppBootstrap.Instance != null && AppBootstrap.Instance.Database != null
                        ? AppBootstrap.Instance.Database
                        : Resources.Load<GameDatabaseSO>("GameDatabaseSO");
                    if (db != null)
                        parcelData = db.GetParcel(parcelIndexId);
                }
                return parcelData;
            }
        }

        public int ParcelIndex => parcelData != null ? parcelData.parcelIndex : parcelIndexId;
        public bool IsUnlocked => _isUnlocked;

        private void Start()
        {
            AppBootstrap.EnsureInitialized();
            _ = ParcelData;
            SyncStateFromSave();
        }

        public void SyncStateFromSave()
        {
            var save = SaveManager.Instance != null ? SaveManager.Instance.Data : null;
            bool unlockedInSave = ParcelIndex == 1 || (save != null && save.unlockedParcels != null && save.unlockedParcels.Contains(ParcelIndex));
            ApplyState(unlockedInSave, false);
        }

        private void Update()
        {
            if (_isUnlocked || unlockPad == null || ParcelData == null) return;

            var farmer = FarmerController.Active;
            if (farmer == null) return;

            float distSq = (farmer.transform.position - unlockPad.position).sqrMagnitude;
            if (distSq <= padUnlockRadius * padUnlockRadius)
            {
                _padStayTimer += Time.deltaTime;
                if (_padStayTimer >= 0.65f)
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

        public bool TryUnlock()
        {
            var data = ParcelData;
            if (_isUnlocked || data == null || CurrencyManager.Instance == null)
                return false;

            if (CurrencyManager.Instance.CurrentEra < data.requiredEra)
            {
                GameEvents.RaiseToastMessage($"Bu parsel için Çağ {data.requiredEra} gerekli!");
                return false;
            }

            if (!CurrencyManager.Instance.TrySpendCash(data.unlockCostCash, false))
            {
                GameEvents.RaiseToastMessage($"{data.parcelNameTr} için {BigNumberFormatter.Format(data.unlockCostCash)} Para gerekli.");
                return false;
            }

            var save = SaveManager.Instance.Data;
            if (!save.unlockedParcels.Contains(ParcelIndex))
                save.unlockedParcels.Add(ParcelIndex);

            SaveManager.Instance.SaveNow();
            ApplyState(true, true);
            CurrencyManager.Instance.AddXp(15);
            GameEvents.RaiseParcelUnlocked(ParcelIndex);
            GameEvents.RaiseToastMessage($"{data.parcelNameTr} açıldı!");
            return true;
        }

        private void ApplyState(bool unlocked, bool animate)
        {
            _isUnlocked = unlocked;
            if (lockedVisualRoot != null)
                lockedVisualRoot.SetActive(!unlocked);
            if (unlockedContentRoot != null)
            {
                unlockedContentRoot.SetActive(unlocked);
                if (unlocked && animate)
                    TweenHelper.PunchScale(unlockedContentRoot.transform, Vector3.one, 0.10f, 0.26f);
            }

            var data = ParcelData;
            if (!unlocked && unlockPriceLabel != null && data != null)
                unlockPriceLabel.text = $"Parsel {ParcelIndex}: {data.parcelNameTr}\nArsayı Aç: {BigNumberFormatter.Format(data.unlockCostCash)} Para";
        }
    }
}
