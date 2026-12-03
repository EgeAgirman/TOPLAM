using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class ParcelRowUI : MonoBehaviour
    {
        [SerializeField] private int targetParcelIndex = 2;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private UnityEngine.UI.Button unlockButton;
        [SerializeField] private TMP_Text unlockButtonText;

        private void Awake()
        {
            if (unlockButton != null)
                unlockButton.onClick.AddListener(OnUnlockClicked);
        }

        public void Refresh()
        {
            var mgr = ParcelManager.Instance;
            var ctrl = mgr != null ? mgr.GetParcel(targetParcelIndex) : null;
            if (ctrl == null || ctrl.ParcelData == null) return;

            var data = ctrl.ParcelData;
            if (titleText != null)
                titleText.text = $"Parsel {data.parcelIndex}: {data.parcelNameTr}";

            if (ctrl.IsUnlocked)
            {
                if (unlockButton != null) unlockButton.interactable = false;
                if (unlockButtonText != null) unlockButtonText.text = "Açık";
            }
            else
            {
                double cash = CurrencyManager.Instance != null ? CurrencyManager.Instance.Cash : 0.0;
                int era = CurrencyManager.Instance != null ? CurrencyManager.Instance.CurrentEra : 1;
                bool canAfford = cash + 1e-6 >= data.unlockCostCash && era >= data.requiredEra;
                if (unlockButton != null) unlockButton.interactable = canAfford;
                if (unlockButtonText != null)
                    unlockButtonText.text = $"{BigNumberFormatter.Format(data.unlockCostCash)} Para";
            }
        }

        private void OnUnlockClicked()
        {
            if (ParcelManager.Instance != null && ParcelManager.Instance.TryUnlockParcel(targetParcelIndex))
                Refresh();
        }
    }
}
