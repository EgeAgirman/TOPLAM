using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace EcoFarm
{
    public class SaveManager : MonoBehaviour
    {
        private const string DefaultFileName = "ecofarm_save.json";
        private const float AutoSaveIntervalSeconds = 30f;

        public static SaveManager Instance { get; private set; }
        public static void ResetStatic() => Instance = null;

        public SaveData Data { get; private set; } = new SaveData();
        public long PreviousSessionUnixSeconds { get; private set; }

        private string _saveFilePath;
        private float _autoSaveTimer;
        private bool _isDirty;

        public string SaveFilePath => _saveFilePath;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            if (string.IsNullOrEmpty(_saveFilePath))
                _saveFilePath = Path.Combine(Application.persistentDataPath, DefaultFileName);
        }

        private void Update()
        {
            _autoSaveTimer += Time.unscaledDeltaTime;
            if (_autoSaveTimer >= AutoSaveIntervalSeconds)
            {
                _autoSaveTimer = 0f;
                if (_isDirty)
                    SaveNow();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
                SaveNow();
        }

        private void OnApplicationQuit()
        {
            SaveNow();
        }

        public void MarkDirty()
        {
            _isDirty = true;
        }

        public void InitializeWithCustomPath(string customFilePath)
        {
            _saveFilePath = customFilePath;
        }

        public void LoadOrCreate()
        {
            if (string.IsNullOrEmpty(_saveFilePath))
                _saveFilePath = Path.Combine(Application.persistentDataPath, DefaultFileName);

            string bakPath = _saveFilePath + ".bak";

            if (TryReadValidSave(_saveFilePath, out var loaded))
            {
                Data = loaded;
            }
            else if (TryReadValidSave(bakPath, out var backupLoaded))
            {
                Debug.LogWarning("[SaveManager] Main save missing or invalid; restored from .bak.");
                Data = backupLoaded;
            }
            else
            {
                Data = new SaveData();
                if (!Data.unlockedParcels.Contains(1))
                    Data.unlockedParcels.Add(1);
            }

            if (Data.unlockedParcels == null)
                Data.unlockedParcels = new System.Collections.Generic.List<int> { 1 };
            if (!Data.unlockedParcels.Contains(1))
                Data.unlockedParcels.Add(1);

            PreviousSessionUnixSeconds = Data.lastSaveUnixSeconds;
            _isDirty = false;
        }

        public void SaveNow()
        {
            if (Data == null)
                Data = new SaveData();

            if (string.IsNullOrEmpty(_saveFilePath))
                _saveFilePath = Path.Combine(Application.persistentDataPath, DefaultFileName);

            Data.lastSaveUnixSeconds = TimeService.GetUtcUnixSeconds();
            Data.payloadChecksum = ComputeChecksum(Data);

            string json = JsonUtility.ToJson(Data, true);
            string tmpPath = _saveFilePath + ".tmp";
            string bakPath = _saveFilePath + ".bak";

            string dir = Path.GetDirectoryName(_saveFilePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(tmpPath, json, Encoding.UTF8);

            if (File.Exists(_saveFilePath))
            {
                File.Copy(_saveFilePath, bakPath, true);
                File.Delete(_saveFilePath);
            }

            File.Move(tmpPath, _saveFilePath);
            _isDirty = false;
        }

        public static bool TryReadValidSave(string path, out SaveData result)
        {
            result = null;
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return false;

            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json))
                    return false;

                var parsed = JsonUtility.FromJson<SaveData>(json);
                if (parsed == null)
                    return false;

                string savedHash = parsed.payloadChecksum;
                string expectedHash = ComputeChecksum(parsed);
                if (string.IsNullOrEmpty(savedHash) || !string.Equals(savedHash, expectedHash, StringComparison.OrdinalIgnoreCase))
                    return false;

                result = parsed;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static string ComputeChecksum(SaveData data)
        {
            string prev = data.payloadChecksum;
            data.payloadChecksum = "";
            string canonical = JsonUtility.ToJson(data, false) + "|" + constChecksumSalt;
            data.payloadChecksum = prev;

            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(canonical));
                var sb = new StringBuilder(bytes.Length * 2);
                for (int i = 0; i < bytes.Length; i++)
                    sb.Append(bytes[i].ToString("x2"));
                return sb.ToString();
            }
        }

        private const string constChecksumSalt = "EcoFarmTycoon_v1_Salt";
    }
}
