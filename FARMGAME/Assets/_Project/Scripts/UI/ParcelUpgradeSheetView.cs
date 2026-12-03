using UnityEngine;

namespace EcoFarm
{
    public class ParcelUpgradeSheetView : MonoBehaviour
    {
        [SerializeField] private BuildableSlotRowUI[] slotRows;
        [SerializeField] private ParcelRowUI[] parcelRows;

        private void OnEnable()
        {
            GameEvents.OnCashChanged += HandleCashChanged;
            GameEvents.OnParcelUnlocked += HandleParcelUnlocked;
            GameEvents.OnBuildingSlotChanged += HandleBuildingSlotChanged;
            GameEvents.OnBarnInventoryChanged += RefreshAll;
            RefreshAll();
        }

        private void OnDisable()
        {
            GameEvents.OnCashChanged -= HandleCashChanged;
            GameEvents.OnParcelUnlocked -= HandleParcelUnlocked;
            GameEvents.OnBuildingSlotChanged -= HandleBuildingSlotChanged;
            GameEvents.OnBarnInventoryChanged -= RefreshAll;
        }

        private void HandleCashChanged(double _) => RefreshAll();
        private void HandleParcelUnlocked(int _) => RefreshAll();
        private void HandleBuildingSlotChanged(string _) => RefreshAll();

        public void RefreshAll()
        {
            if (slotRows != null)
            {
                for (int i = 0; i < slotRows.Length; i++)
                {
                    if (slotRows[i] != null)
                        slotRows[i].Refresh();
                }
            }

            if (parcelRows != null)
            {
                for (int i = 0; i < parcelRows.Length; i++)
                {
                    if (parcelRows[i] != null)
                        parcelRows[i].Refresh();
                }
            }
        }
    }
}
