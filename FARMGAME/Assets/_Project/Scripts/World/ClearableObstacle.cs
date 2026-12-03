using TMPro;
using UnityEngine;
using UnityEngine.AI;

namespace EcoFarm
{
    public class ClearableObstacle : MonoBehaviour
    {
        [SerializeField] private string obstacleId = "obs_01";
        [SerializeField] private int stoneReward = 2;
        [SerializeField] private float clearDuration = 0.85f;
        [SerializeField] private float clearRadius = 2.4f;
        [SerializeField] private TMP_Text worldLabel;

        private float _progress;
        private Vector3 _baseScale;

        public string ObstacleId => obstacleId;
        public bool IsCleared => !gameObject.activeSelf;

        private void Awake()
        {
            _baseScale = transform.localScale;
            var navObs = GetComponent<NavMeshObstacle>();
            if (navObs != null)
                navObs.carving = true;
        }

        private void Start()
        {
            AppBootstrap.EnsureInitialized();
            var save = SaveManager.Instance != null ? SaveManager.Instance.Data : null;
            if (save != null && save.clearedObstacleIds != null && save.clearedObstacleIds.Contains(obstacleId))
            {
                gameObject.SetActive(false);
                return;
            }

            if (worldLabel != null)
                worldLabel.text = stoneReward > 0 ? $"Temizle (+{stoneReward} Taş)" : "Temizle";
        }

        private void Update()
        {
            var farmer = FarmerController.Active;
            if (farmer == null) return;

            float distSq = (farmer.transform.position - transform.position).sqrMagnitude;
            if (distSq > clearRadius * clearRadius)
            {
                _progress = Mathf.Max(0f, _progress - Time.deltaTime * 0.5f);
                return;
            }

            _progress += Time.deltaTime;
            if (_progress >= clearDuration)
                CompleteClear();
        }

        public void CompleteClear()
        {
            var save = SaveManager.Instance != null ? SaveManager.Instance.Data : null;
            if (save != null && !save.clearedObstacleIds.Contains(obstacleId))
                save.clearedObstacleIds.Add(obstacleId);

            if (stoneReward > 0 && CurrencyManager.Instance != null)
                CurrencyManager.Instance.AddStone(stoneReward, true);
            else if (SaveManager.Instance != null)
                SaveManager.Instance.SaveNow();

            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.AddXp(3);

            GameEvents.RaiseObstacleCleared(obstacleId, stoneReward);
            if (stoneReward > 0)
                GameEvents.RaiseToastMessage($"Engel temizlendi! +{stoneReward} Taş");

            gameObject.SetActive(false);
        }
    }
}
