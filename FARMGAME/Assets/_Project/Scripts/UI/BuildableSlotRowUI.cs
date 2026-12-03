using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class BuildableSlotRowUI : MonoBehaviour
    {
        [SerializeField] private string targetSlotId;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text subtitleText;
        [SerializeField] private UnityEngine.UI.Button actionButton;
        [SerializeField] private UnityEngine.UI.Image actionButtonBg;
        [SerializeField] private TMP_Text actionButtonText;

        private static readonly Color BuyGoldColor = new Color(0.82f, 0.53f, 0.24f, 1f);
        private static readonly Color UpgradeGreenColor = new Color(0.18f, 0.66f, 0.44f, 1f);
        private static readonly Color MaxedGreyColor = new Color(0.42f, 0.47f, 0.51f, 1f);

        private void Awake()
        {
            if (actionButton != null)
                actionButton.onClick.AddListener(OnActionClicked);
        }

        public void BindSlotId(string slotId)
        {
            targetSlotId = slotId;
            Refresh();
        }

        public void Refresh()
        {
            var slot = BuildableSlot.FindById(targetSlotId);
            if (slot == null)
            {
                gameObject.SetActive(false);
                return;
            }

            bool parcelOpen = slot.IsParentParcelUnlocked();
            gameObject.SetActive(parcelOpen);
            if (!parcelOpen)
                return;

            double cash = CurrencyManager.Instance != null ? CurrencyManager.Instance.Cash : 0.0;

            if (!slot.IsUnlocked)
            {
                if (titleText != null)
                    titleText.text = $"{slot.DisplayNameTr}  <color=#8B5A3C>(Kilitli)</color>";
                if (subtitleText != null)
                    subtitleText.text = $"Yeni Yapı • {slot.PerkSummaryTr}";

                if (actionButtonBg != null)
                    actionButtonBg.color = BuyGoldColor;
                if (actionButton != null)
                    actionButton.interactable = cash + 1e-6 >= slot.UnlockCostCash;
                if (actionButtonText != null)
                    actionButtonText.text = $"Satın Al\n{BigNumberFormatter.Format(slot.UnlockCostCash)} Para";
            }
            else if (slot.IsMaxLevel)
            {
                if (titleText != null)
                    titleText.text = $"{slot.DisplayNameTr}  <color=#2EA86F>[MAX Sv.{slot.Level}]</color>";
                if (subtitleText != null)
                    subtitleText.text = slot.PerkSummaryTr;

                if (actionButtonBg != null)
                    actionButtonBg.color = MaxedGreyColor;
                if (actionButton != null)
                    actionButton.interactable = false;
                if (actionButtonText != null)
                    actionButtonText.text = "Maksimum";
            }
            else
            {
                double upgCost = slot.GetNextUpgradeCost();
                if (titleText != null)
                    titleText.text = $"{slot.DisplayNameTr}  <color=#2EA86F>[Sv.{slot.Level}]</color>";
                if (subtitleText != null)
                    subtitleText.text = $"Sv.{slot.Level} -> Sv.{slot.Level + 1} • {slot.PerkSummaryTr}";

                if (actionButtonBg != null)
                    actionButtonBg.color = UpgradeGreenColor;
                if (actionButton != null)
                    actionButton.interactable = cash + 1e-6 >= upgCost;
                if (actionButtonText != null)
                    actionButtonText.text = $"Geliştir\n{BigNumberFormatter.Format(upgCost)} Para";
            }
        }

        private void OnActionClicked()
        {
            var slot = BuildableSlot.FindById(targetSlotId);
            if (slot == null) return;

            if (!slot.IsUnlocked)
                slot.TryUnlock();
            else
                slot.TryUpgrade();

            Refresh();
        }
    }
}
