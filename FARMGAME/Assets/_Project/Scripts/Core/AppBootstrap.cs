using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EcoFarm
{
    public class AppBootstrap : MonoBehaviour
    {
        public static AppBootstrap Instance { get; private set; }
        public static void ResetStatic() => Instance = null;

        [SerializeField] private GameDatabaseSO database;
        [SerializeField] private bool autoLoadFarmMainOnStart = false;
        [SerializeField] private string mainSceneName = "FarmMain";
        [SerializeField] private float bootSplashSeconds = 0.45f;

        public GameDatabaseSO Database => database;

        public static AppBootstrap EnsureInitialized()
        {
            if (Instance != null)
                return Instance;

            var existing = FindAnyObjectByType<AppBootstrap>();
            if (existing != null)
            {
                existing.InitServices();
                return existing;
            }

            var root = new GameObject("AppBootstrap");
            DontDestroyOnLoad(root);
            var boot = root.AddComponent<AppBootstrap>();
            boot.InitServices();
            return boot;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitServices();
        }

        private void Start()
        {
            if (autoLoadFarmMainOnStart)
                StartCoroutine(LoadMainSceneRoutine());
        }

        private void InitServices()
        {
            Application.targetFrameRate = 60;

            if (database == null)
                database = Resources.Load<GameDatabaseSO>("GameDatabaseSO");

            if (SaveManager.Instance == null)
            {
                var saveGo = new GameObject("SaveManager");
                saveGo.transform.SetParent(transform);
                var sm = saveGo.AddComponent<SaveManager>();
                sm.LoadOrCreate();
            }

            if (CurrencyManager.Instance == null)
            {
                var currGo = new GameObject("CurrencyManager");
                currGo.transform.SetParent(transform);
                currGo.AddComponent<CurrencyManager>();
            }

            CurrencyManager.Instance.BroadcastAll();
        }

        private IEnumerator LoadMainSceneRoutine()
        {
            if (bootSplashSeconds > 0f)
                yield return new WaitForSecondsRealtime(bootSplashSeconds);

            if (!string.IsNullOrEmpty(mainSceneName) && SceneManager.GetActiveScene().name != mainSceneName)
                SceneManager.LoadScene(mainSceneName);
        }
    }
}
