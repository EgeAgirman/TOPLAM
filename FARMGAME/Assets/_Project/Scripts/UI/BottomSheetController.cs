using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class BottomSheetController : MonoBehaviour
    {
        [SerializeField] private RectTransform sheetContainer;
        [SerializeField] private TMP_Text sheetTitleText;
        [SerializeField] private UnityEngine.UI.Button closeButton;
        [SerializeField] private GameObject[] tabContents; // 0:Market, 1:PC, 2:Upgrade, 3:Stone, 4:Shop
        [SerializeField] private string[] tabTitles =
        {
            "Çiftlik Pazarı (1x Hızlı Satış)",
            "Çiftlik PC Sipariş Terminali (Faz 2)",
            "Parseller & Geliştirmeler",
            "Özel Taş Mağazası (Faz 2)",
            "Zümrüt Mağazası & Boostlar (Faz 2)"
        };

        private int _activeTabIndex = -1;
        private Vector2 _openAnchoredPosition;
        private bool _capturedOpenPos;

        public int ActiveTabIndex => _activeTabIndex;
        public bool IsOpen => _activeTabIndex >= 0;

        private void Awake()
        {
            CacheOpenPosition();
            if (closeButton != null)
                closeButton.onClick.AddListener(CloseSheet);
            CloseImmediate();
        }

        private void CacheOpenPosition()
        {
            if (!_capturedOpenPos && sheetContainer != null)
            {
                _openAnchoredPosition = sheetContainer.anchoredPosition;
                _capturedOpenPos = true;
            }
        }

        public void ToggleTab(int tabIndex)
        {
            if (_activeTabIndex == tabIndex)
            {
                CloseSheet();
                return;
            }

            OpenTab(tabIndex);
        }

        public void OpenTab(int tabIndex)
        {
            if (tabContents == null || tabIndex < 0 || tabIndex >= tabContents.Length)
                return;

            CacheOpenPosition();
            _activeTabIndex = tabIndex;
            if (sheetContainer != null)
            {
                sheetContainer.gameObject.SetActive(true);
                sheetContainer.anchoredPosition = _openAnchoredPosition + new Vector2(0f, -720f);
                TweenHelper.SlideAnchoredPosition(sheetContainer, _openAnchoredPosition, 0.18f);
            }

            if (sheetTitleText != null && tabTitles != null && tabIndex < tabTitles.Length)
                sheetTitleText.text = tabTitles[tabIndex];

            for (int i = 0; i < tabContents.Length; i++)
            {
                if (tabContents[i] != null)
                    tabContents[i].SetActive(i == tabIndex);
            }
        }

        public void CloseSheet()
        {
            _activeTabIndex = -1;
            if (sheetContainer != null)
                sheetContainer.gameObject.SetActive(false);
        }

        private void CloseImmediate()
        {
            _activeTabIndex = -1;
            if (sheetContainer != null)
                sheetContainer.gameObject.SetActive(false);
        }
    }
}
