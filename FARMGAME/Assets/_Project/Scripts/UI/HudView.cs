using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class HudView : MonoBehaviour
    {
        [Header("Top Currencies & Level")]
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private UnityEngine.UI.Image xpFillImage;
        [SerializeField] private TMP_Text cashText;
        [SerializeField] private TMP_Text emeraldsText;
        [SerializeField] private TMP_Text stoneText;

        [Header("Secondary Strip (Carry, Barn, Guidance)")]
        [SerializeField] private TMP_Text carryAndBarnText;
        [SerializeField] private TMP_Text objectiveBannerText;
        [SerializeField] private TMP_Text toastText;

        [Header("Quick Side Controls")]
        [SerializeField] private UnityEngine.UI.Button mapToggleButton;
        [SerializeField] private TMP_Text mapToggleLabel;

        [Header("Bottom Navigation")]
        [SerializeField] private BottomSheetController bottomSheet;
        [SerializeField] private UnityEngine.UI.Button[] bottomTabButtons;

        private float _toastTimer;
        private IsometricCameraController _cameraController;

        private void Awake()
        {
            if (mapToggleButton != null)
                mapToggleButton.onClick.AddListener(OnMapToggleClicked);

            if (bottomTabButtons != null)
            {
                for (int i = 0; i < bottomTabButtons.Length; i++)
                {
                    int capturedIndex = i;
                    if (bottomTabButtons[i] != null)
                        bottomTabButtons[i].onClick.AddListener(() => OnBottomTabClicked(capturedIndex));
                }
            }
        }

        private void OnEnable()
        {
            GameEvents.OnCashChanged += HandleCashChanged;
            GameEvents.OnEmeraldsChanged += HandleEmeraldsChanged;
            GameEvents.OnStoneChanged += HandleStoneChanged;
            GameEvents.OnLevelProgressChanged += HandleLevelProgress;
            GameEvents.OnBarnInventoryChanged += RefreshCarryAndBarn;
            GameEvents.OnPlayerCarryChanged += HandlePlayerCarryChanged;
            GameEvents.OnParcelUnlocked += HandleParcelUnlocked;
            GameEvents.OnBuildingSlotChanged += HandleBuildingSlotChanged;
            GameEvents.OnToastMessage += ShowToast;
        }

        private void OnDisable()
        {
            GameEvents.OnCashChanged -= HandleCashChanged;
            GameEvents.OnEmeraldsChanged -= HandleEmeraldsChanged;
            GameEvents.OnStoneChanged -= HandleStoneChanged;
            GameEvents.OnLevelProgressChanged -= HandleLevelProgress;
            GameEvents.OnBarnInventoryChanged -= RefreshCarryAndBarn;
            GameEvents.OnPlayerCarryChanged -= HandlePlayerCarryChanged;
            GameEvents.OnParcelUnlocked -= HandleParcelUnlocked;
            GameEvents.OnBuildingSlotChanged -= HandleBuildingSlotChanged;
            GameEvents.OnToastMessage -= ShowToast;
        }

        private void Start()
        {
            AppBootstrap.EnsureInitialized();
            _cameraController = FindAnyObjectByType<IsometricCameraController>();
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.BroadcastAll();
            RefreshCarryAndBarn();
            RefreshObjectiveHint();
            SetToastVisible(false);
        }

        private void Update()
        {
            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f)
                    SetToastVisible(false);
            }
        }

        public void OpenBottomTab(int tabIndex)
        {
            if (bottomSheet != null)
                bottomSheet.OpenTab(tabIndex);
        }

        private void OnBottomTabClicked(int tabIndex)
        {
            if (bottomSheet != null)
                bottomSheet.ToggleTab(tabIndex);
        }

        private void OnMapToggleClicked()
        {
            if (_cameraController == null)
                _cameraController = FindAnyObjectByType<IsometricCameraController>();
            if (_cameraController == null) return;

            _cameraController.ToggleMapMode();
            if (mapToggleLabel != null)
                mapToggleLabel.text = _cameraController.IsFreeMapMode ? "Çiftçi" : "Harita";
        }

        private void HandleCashChanged(double cash)
        {
            if (cashText != null)
            {
                cashText.text = $"Para: {BigNumberFormatter.Format(cash)}";
                TweenHelper.PunchScale(cashText.transform, Vector3.one, 0.12f, 0.18f);
            }
            RefreshObjectiveHint();
        }

        private void HandleEmeraldsChanged(int emeralds)
        {
            if (emeraldsText != null)
                emeraldsText.text = $"Zümrüt: {emeralds}";
        }

        private void HandleStoneChanged(int stone)
        {
            if (stoneText != null)
            {
                stoneText.text = $"Taş: {stone}";
                TweenHelper.PunchScale(stoneText.transform, Vector3.one, 0.12f, 0.18f);
            }
            RefreshObjectiveHint();
        }

        private void HandleLevelProgress(int level, int xp, int needed)
        {
            if (levelText != null)
                levelText.text = $"Sv.{level}";
            if (xpFillImage != null)
                xpFillImage.fillAmount = needed > 0 ? Mathf.Clamp01((float)xp / needed) : 0f;
        }

        private void HandlePlayerCarryChanged(int _, int __) => RefreshCarryAndBarn();
        private void HandleParcelUnlocked(int _) => RefreshObjectiveHint();
        private void HandleBuildingSlotChanged(string _)
        {
            RefreshCarryAndBarn();
            RefreshObjectiveHint();
        }

        private void RefreshCarryAndBarn()
        {
            if (carryAndBarnText == null) return;
            var farmer = FarmerController.Active;
            int carry = (farmer != null && farmer.CarryStack != null) ? farmer.CarryStack.CurrentCount : 0;
            int carryMax = (farmer != null && farmer.CarryStack != null) ? farmer.CarryStack.MaxCapacity : 7;

            if (BarnStorage.Instance != null)
                carryAndBarnText.text = $"Sırt: {carry}/{carryMax}   |   Ambar (Sv.{BarnStorage.Instance.BarnLevel}): {BarnStorage.Instance.TotalStored}/{BarnStorage.Instance.Capacity}";
            else
                carryAndBarnText.text = $"Sırt: {carry}/{carryMax}   |   Ambar: Kilitli (35 Para)";

            RefreshObjectiveHint();
        }

        private void RefreshObjectiveHint()
        {
            if (objectiveBannerText == null) return;
            var save = SaveManager.Instance != null ? SaveManager.Instance.Data : null;
            if (save == null || save.unlockedBuildingSlots == null) return;

            bool hasMarket = save.unlockedBuildingSlots.Contains("slot_market");
            bool hasBarn = save.unlockedBuildingSlots.Contains("slot_barn");
            bool hasPlot2 = save.unlockedBuildingSlots.Contains("slot_plot_02");
            bool hasP2 = save.unlockedParcels.Contains(2);
            bool hasMill = save.unlockedBuildingSlots.Contains("slot_mill_01");
            bool hasP3 = save.unlockedParcels.Contains(3);
            bool hasQuarry = save.unlockedBuildingSlots.Contains("slot_quarry_01");
            bool hasP4 = save.unlockedParcels.Contains(4);
            bool hasBakery = save.unlockedBuildingSlots.Contains("slot_bakery_01");

            if (!hasMarket)
                objectiveBannerText.text = "Adım 1: Tarla #1'den Buğday biç -> Köy Kutusu'na sat -> Pazar Alanı'nı (20 Para) satın al!";
            else if (!hasBarn)
                objectiveBannerText.text = "Adım 2: Ürünleri Pazar'a götürüp 1.25x'e sat -> Ambar & Silo'yu (35 Para) satın al!";
            else if (!hasPlot2)
                objectiveBannerText.text = "Adım 3: Buğday Tarlası #2'yi (50 Para) satın al veya Tarla #1'i geliştir!";
            else if (!hasP2)
                objectiveBannerText.text = "Adım 4: Geliştir menüsünden veya tabeladan Parsel 2'yi (95 Para) aç!";
            else if (!hasMill)
                objectiveBannerText.text = "Adım 5: Parsel 2'deki Un Değirmeni'ni (125 Para) satın al (2 Buğday -> 1 Un = 22+ Para)!";
            else if (!hasP3)
                objectiveBannerText.text = "Adım 6: Un satarak güçlen -> Parsel 3 Kayalık Alanı (260 Para) aç!";
            else if (!hasQuarry)
                objectiveBannerText.text = "Adım 7: Taş Ocağı #1'i (330 Para) kur ve kayaları temizle!";
            else if (!hasP4 || !hasBakery)
                objectiveBannerText.text = "Adım 8: Parsel 4'ü (420 Para) aç ve Köy Fırını'nı (540 Para) kur!";
            else
                objectiveBannerText.text = "Harika! Tarlaları, Pazar'ı ve Fırın'ı geliştirerek Sera (Parsel 5: 860 Para) çağına ilerle!";
        }

        private void ShowToast(string message)
        {
            if (toastText == null || string.IsNullOrEmpty(message)) return;
            toastText.text = message;
            SetToastVisible(true);
            _toastTimer = 2.6f;
        }

        private void SetToastVisible(bool visible)
        {
            if (toastText == null) return;
            Transform banner = toastText.transform.parent;
            if (banner != null && banner.name == "ToastBanner")
                banner.gameObject.SetActive(visible);
            else
                toastText.gameObject.SetActive(visible);
        }
    }
}
